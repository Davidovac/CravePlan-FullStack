# Data Model: Thin Controllers, Error Middleware & Admin Panel

**Branch**: `008-thin-controllers-admin-panel` | **Date**: 2026-03-26

---

## 1. Domain Exceptions (`CravePlan.Domain/Exceptions/`)

### `DomainException` (abstract base)

```
DomainException
├── Message: string     — human-readable description (returned in error body)
└── (abstract)
```

Concrete types and their HTTP mappings (resolved in `ErrorHandlingMiddleware`):

| Class | HTTP Status | Typical Trigger |
|---|---|---|
| `NotFoundException` | 404 | Entity not found by ID or key |
| `ForbiddenException` | 403 | User authenticated but not permitted to act on resource |
| `ConflictException` | 409 | Duplicate entity or conflicting state |
| `BusinessRuleViolationException` | 422 | Domain rule broken (limit, plan state, invalid key) |

All constructors accept a single `string message`. No additional properties needed for current scope.

---

## 2. ApplicationUser Extension (`CravePlan.Infrastructure/Identity/`)

Extends existing `ApplicationUser : IdentityUser`:

| Field | Type | Default | Notes |
|---|---|---|---|
| `FirstName` | `string` | `""` | Required for admin search and invite email |
| `LastName` | `string` | `""` | Required for admin search |
| `IsDeactivated` | `bool` | `false` | Soft-delete flag; deactivated users excluded from listings and blocked from login |

**Migration**: `AddAdminUserFields` — adds three columns to `AspNetUsers` table.

**Validation rules**:
- Login rejected with `ForbiddenException("Account has been deactivated.")` if `IsDeactivated = true`
- Deactivation blocked (throws `BusinessRuleViolationException`) if user is an Owner with ≥ 1 active restaurant or an active OwnerPlan

---

## 3. OwnerPlan Assignment DTO Simplification

### Existing `CreateOwnerPlanDto` → Replaced by:

**`AssignPlanDto`** (client-facing, User/Admin → backend)

| Field | Type | Required | Notes |
|---|---|---|---|
| `PlanId` | `Guid` | Yes | The plan to assign; backend resolves all plan details |

All other OwnerPlan properties are server-controlled:
- `OwnerId` — resolved from auth context (user endpoint) or from route/body (admin endpoint)
- `StartedAt` — `DateTime.UtcNow` (set by service)
- `ExpiresAt` — `null` (not yet time-limited)
- `TrialEndsAt` — `null`
- `AutoRenew` — `true` (default)
- `MaxRestaurants`, `MaxMenusPerRestaurant`, `ReservationEnabled`, `Features` — all copied from resolved `Plan`

**`AdminAssignPlanDto`** (admin route only)

| Field | Type | Required | Notes |
|---|---|---|---|
| `OwnerId` | `Guid` | Yes | Target owner; resolved from route param in controller |
| `PlanId` | `Guid` | Yes | Plan to assign |

---

## 4. Admin DTOs (`CravePlan.Application/DTOs/Admin/`)

### `UserDto` (response)

| Field | Type | Notes |
|---|---|---|
| `Id` | `string` | ASP.NET Core Identity user ID |
| `Email` | `string` | |
| `FirstName` | `string` | |
| `LastName` | `string` | |
| `Roles` | `IReadOnlyList<string>` | e.g., `["Customer"]`, `["Owner"]`, `["Administrator"]` |
| `IsDeactivated` | `bool` | |
| `CreatedAt` | `DateTime` | Mapped from `LockoutEnd` placeholder or separate field |

### `CreateUserInviteDto` (request — admin creates user)

| Field | Type | Required | Notes |
|---|---|---|---|
| `Email` | `string` | Yes | Must be unique |
| `FirstName` | `string` | Yes | |
| `LastName` | `string` | Yes | |

> No password field — invite flow generates a token and sends it via `IEmailService`.

### `UpdateUserDto` (request — admin edits user)

| Field | Type | Required | Notes |
|---|---|---|---|
| `Email` | `string` | Yes | |
| `FirstName` | `string` | Yes | |
| `LastName` | `string` | Yes | |

> Role field intentionally absent — role changes via dedicated promote action.

### `UserSearchQueryDto` (query params — admin search)

| Field | Type | Default | Notes |
|---|---|---|---|
| `Query` | `string?` | `null` | Partial match against FirstName, LastName, Email (case-insensitive LIKE) |
| `Page` | `int` | `1` | |
| `PageSize` | `int` | `20` | |

### `AdminOwnerDto` (response)

| Field | Type | Notes |
|---|---|---|
| `Id` | `Guid` | Owner record ID |
| `UserId` | `string` | Linked ApplicationUser ID |
| `Email` | `string` | Denormalized for display |
| `FirstName` | `string` | Denormalized for display |
| `LastName` | `string` | Denormalized for display |
| `ActivePlan` | `OwnerPlanDto?` | Current active plan (null if none) |
| `PlanHistory` | `IReadOnlyList<OwnerPlanDto>` | All plans (past + active) |
| `CreatedAt` | `DateTime` | |

### `AddFeatureOverrideDto` (request)

| Field | Type | Required | Notes |
|---|---|---|---|
| `Key` | `string` | Yes | Must match a key in the active Plan's Features set |
| `Value` | `JsonElement` | Yes | New value for the override |

---

## 5. Service Interfaces

### `IAdminUserService` (new — `CravePlan.Application/Interfaces/`)

```
IAdminUserService
├── GetAllAsync(UserSearchQueryDto query) → Task<IReadOnlyList<UserDto>>
├── GetByIdAsync(string id) → Task<UserDto>              // throws NotFoundException
├── CreateInviteAsync(CreateUserInviteDto dto) → Task<UserDto>  // throws ConflictException if email exists
├── UpdateAsync(string id, UpdateUserDto dto) → Task<UserDto>   // throws NotFoundException
├── DeactivateAsync(string id) → Task                    // throws NotFoundException, BusinessRuleViolationException
└── PromoteToOwnerAsync(string id) → Task<OwnerDto>      // throws NotFoundException, ConflictException
```

### `IEmailService` (new — `CravePlan.Application/Interfaces/`)

```
IEmailService
└── SendInviteAsync(string email, string firstName, string inviteUrl) → Task
```

---

## 6. Middleware

### `ErrorHandlingMiddleware` (new — `CravePlan.Api/Middleware/`)

Registered in `Program.cs` **before** `UseAuthentication` and controllers.

**Mapping table**:

| Exception | HTTP Status | `type` (ProblemDetails) |
|---|---|---|
| `NotFoundException` | 404 | `errors.not-found` |
| `ForbiddenException` | 403 | `errors.forbidden` |
| `ConflictException` | 409 | `errors.conflict` |
| `BusinessRuleViolationException` | 422 | `errors.business-rule-violation` |
| Any other `Exception` | 500 | `errors.internal` (no internal details exposed) |

**Response body** (RFC 7807 ProblemDetails):

```json
{
  "type": "errors.business-rule-violation",
  "title": "Business rule violation",
  "status": 422,
  "detail": "Restaurant limit reached for current plan. Upgrade to add more restaurants.",
  "traceId": "00-abc123..."
}
```

---

## 7. Entity & OwnerPlan Domain Method

### `OwnerPlan.AddFeatureOverride(string key, JsonElement value, IReadOnlyDictionary<string, JsonElement> planFeatures)`

**Validation rule**: `key` must exist in `planFeatures`. If not, throws `BusinessRuleViolationException($"Feature key '{key}' is not valid for the assigned plan.")`.

**Mutation**: Sets or overwrites `FeaturesOverrides[key] = value`.

---

## 8. State Transitions

### User lifecycle

```
Active (IsDeactivated = false)
  └── [Admin: Deactivate] ──→ Deactivated (IsDeactivated = true)
                                  (blocked if Owner with active resources)
Active
  └── [Admin: Promote to Owner] ──→ Owner role assigned + Owner record created
                                     (blocked if already an Owner)
```

### OwnerPlan lifecycle (unchanged, documented for clarity)

```
Created (IsActive = true, IsCancelled = false)
  └── [Admin/Service: Cancel] ──→ Cancelled (IsActive = false, IsCancelled = true, CancelledAt = now)
```

---

## 9. Frontend Type Extensions (`frontend/src/types/index.ts`)

### New types to add:

```typescript
export interface UserDto {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  isDeactivated: boolean;
}

export interface CreateUserInviteDto {
  email: string;
  firstName: string;
  lastName: string;
}

export interface UpdateUserDto {
  email: string;
  firstName: string;
  lastName: string;
}

export interface AdminOwnerDto {
  id: string;
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  activePlan: OwnerPlanDto | null;
  planHistory: OwnerPlanDto[];
  createdAt: string;
}

export interface AddFeatureOverrideDto {
  key: string;
  value: unknown;
}

// Replace CreateOwnerPlanDto with:
export interface AssignPlanDto {
  planId: string;
}
```

### Modified types:
- `CreateOwnerPlanDto` — remove all fields except `planId`; rename to `AssignPlanDto` in new service calls (or keep as alias for backward compat)
