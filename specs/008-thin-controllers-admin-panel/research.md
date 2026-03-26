# Research: Thin Controllers, Error Middleware & Admin Panel

**Branch**: `008-thin-controllers-admin-panel` | **Date**: 2026-03-26

## Decision 1: Error-Handling Strategy — Domain Exceptions + Middleware

**Decision**: Introduce a thin `DomainException` class hierarchy in `CravePlan.Domain/Exceptions/` and a single `ErrorHandlingMiddleware` in `CravePlan.Api/Middleware/` that maps them to structured ProblemDetails HTTP responses.

**Rationale**:
- Eliminates all in-controller switch expressions across all 6 controllers (currently every Create action has one).
- Single location for HTTP error mapping means changing an error's status code requires one line change in the middleware, not N controller changes.
- Controllers become pure HTTP translators: verify auth context, call service, return Ok/Created/NoContent.
- Consistent response shape (RFC 7807 ProblemDetails) across the entire API automatically.
- ASP.NET Core's `IMiddleware` lifecycle fits perfectly — no additional packages needed.

**Alternatives Considered**:
- `Result<T, E>` types with `ActionResult` extension mapper on `ControllerBase` — reduces boilerplate less than exceptions; callers still must pattern-match; adds generic type complexity for no gain.
- Keep existing `(T?, ErrorEnum?)` return pattern + per-controller switch — zero improvement; rules this out by definition.
- `IExceptionHandler` (ASP.NET Core 8+ interface) — nearly identical to custom middleware but adds a layer of abstraction for no benefit in this project's size.

---

## Decision 2: Domain Exception Hierarchy Design

**Decision**: Flat hierarchy: `DomainException` base (abstract) with four concrete types:

| Exception Type | HTTP Status | Use Case |
|---|---|---|
| `NotFoundException` | 404 Not Found | Entity not found by id/key |
| `ForbiddenException` | 403 Forbidden | Authenticated user lacks permission to act on resource |
| `ConflictException` | 409 Conflict | Duplicate entity / state conflict (e.g., user already Owner) |
| `BusinessRuleViolationException` | 422 Unprocessable Entity | Domain rule broken (plan limit, active plan exists, invalid override key) |

**Rationale**:
- Four exception types cover all current error enum values across all controllers.
- Flat hierarchy keeps middleware switch statement simple and readable.
- Each exception carries a `string Message` for structured, human-readable error bodies.
- Avoids a complex exception taxonomy that would become a maintenance burden.

**Alternatives Considered**:
- One generic `DomainException` with embedded error code — harder to distinguish HTTP mapping; controllers/services can't convey semantic intent clearly without pattern-matching on a code string.
- Full exception hierarchy per bounded context — over-engineered for current scale; ruled out.

---

## Decision 3: Existing Service Refactoring Approach

**Decision**: Replace all `return (null, SomeError.XYZ)` statements in services with `throw new ConcreteException(message)`. Remove error enum types declared in Application interfaces. Update all callsites in controllers (remove switch expressions, return `Ok(result)` or `Created...`).

**Rationale**:
- Service method signatures simplify from `Task<(T?, ErrorEnum?)>` to `Task<T>` — callers no longer need to destructure tuples or handle `null` result + non-null error combinations.
- Eliminates the "impossible state" problem where both result and error could theoretically be null.
- Tests become simpler: assert that a method `throws NotFoundException` rather than deconstruct a tuple.

**Affected services**:
- `OwnerPlanService.CreateAsync` → throws `NotFoundException` (owner/plan), `ConflictException` (active plan)
- `OwnerService.CreateAsync` → throws `NotFoundException` (user), `ConflictException` (already owner)
- `CustomerService.CreateAsync` → throws `NotFoundException` (user), `ConflictException` (already exists)
- `RestaurantService.CreateAsync` → throws `NotFoundException` (owner), `BusinessRuleViolationException` (no plan, limit reached)

---

## Decision 4: OwnerPlan Assignment Contract — `planId` Only

**Decision**: Replace `CreateOwnerPlanDto` (6 fields) with `AssignPlanDto { Guid PlanId }`. The `OwnerId` is resolved in the controller from the authenticated user's identity claim. `StartedAt = DateTime.UtcNow` is defaulted by the service. `ExpiresAt`, `TrialEndsAt` initially null (time limits are not yet a business requirement in the current spec). `AutoRenew = true` defaulted by the service.

**Rationale**:
- Client must not supply plan financial terms — this is a security gap.
- `OwnerId` should never come from the request body for a user-facing endpoint (resolved from auth context).
- Simpler client contract: fewer fields = fewer opportunities for client inconsistency.
- The existing `OwnerPlanService.CreateAsync` already resolves the `Plan` from storage — the refactor only removes the unnecessary DTO fields.

**Admin assignment**: Admin-initiated plan assignment (US4) uses a separate `AdminAssignPlanDto { Guid OwnerId; Guid PlanId; }` — admin explicitly specifies the target owner, but still no plan data fields.

**Alternatives Considered**:
- Keep `CreateOwnerPlanDto` and just remove sensitive fields — technically equivalent, but renaming to `AssignPlanDto` signals intent more clearly and removes backward-compatibility confusion.

---

## Decision 5: ApplicationUser Extension

**Decision**: Extend `ApplicationUser` with `string FirstName`, `string LastName`, and `bool IsDeactivated`. Generate an EF Core migration. `IsDeactivated = false` by default; soft-deleted users are excluded from all admin listings and cannot log in.

**Rationale**:
- Admin user search by first/last name requires these fields in the Identity store.
- Soft delete via `IsDeactivated` flag preserves referential integrity (existing orders, bookings, audit records remain intact).
- Adding to `ApplicationUser` in Infrastructure keeps the change local to the Identity layer; no Domain entity changes required.

**Login guard**: Add check in `IdentityUserService.LoginAsync` (or auth service) to reject login if `IsDeactivated = true` with a clear "Account deactivated" message.

**Alternatives Considered**:
- Separate `UserProfile` entity in Domain linked to user Id — over-engineering for two simple fields; adds a join to every user query.
- Using ASP.NET Core Claims for first/last name — loses queryability (cannot do `LIKE` search via claims).

---

## Decision 6: Admin User Service Layer

**Decision**: Introduce `IAdminUserService` in `CravePlan.Application/Interfaces/` with `AdminUserService` implementation. This service handles admin-specific user lifecycle: create (invite), update (first/last/email), soft-delete, search-with-filter, and promote-to-owner. It wraps `IUserService` for Identity operations and `IOwnerService` for promotion.

**Rationale**:
- Separates admin user management from general user lookup (`IUserService`) to maintain single-responsibility principle.
- `IUserService` already exists in Domain for basic user operations — extending it would violate SRP and mix admin concerns with customer/auth concerns.
- Admin service lives in Application (not Domain) since it orchestrates across multiple services and is not a domain concept.

---

## Decision 7: Invite Flow — Password-Reset Token Approach

**Decision**: When admin creates a user, the backend creates the account with a random temporary password, immediately calls `UserManager.GeneratePasswordResetTokenAsync()`, and passes the token to `IEmailService.SendInviteAsync(email, token)`. Define `IEmailService` interface in Application. Implement `StubEmailService` in Infrastructure that logs the invite link to the console/logger in development.

**Rationale**:
- ASP.NET Core Identity already has `GeneratePasswordResetTokenAsync` — no new packages required.
- Stubbing the email service in dev allows the invite flow to be fully coded and tested without an SMTP server; production email can be wired later as a separate task.
- Admin never sees the password or the token directly — the token is only passed to the email service.
- This follows ASP.NET Core Identity's recommended invite/welcome pattern.

**Email interface**: `IEmailService.SendInviteAsync(string email, string firstName, string inviteUrl)` — accepts the full invite URL (backend constructs `{frontendBaseUrl}/set-password?token={urlEncodedToken}&email={email}`).

---

## Decision 8: Feature Override Key Validation

**Decision**: When admin adds a feature override to an active `OwnerPlan`, the service looks up the `Plan.Features` dictionary for the owner's active plan and validates that every submitted override key exists in that dictionary. Unknown keys cause a `BusinessRuleViolationException` with a message listing the unrecognised keys.

**Rationale**:
- Prevents typo-driven data corruption in the `FeaturesOverrides` jsonb column.
- Frontend can pre-populate the override key dropdown from the Plan's feature set (already available via the active plan response).
- Server-side validation is essential even if the frontend restricts input.

**Implementation**: `OwnerPlan.AddFeatureOverride(string key, JsonElement value, IReadOnlyDictionary<string, JsonElement> planFeatures)` — domain method validates key membership before mutation.

---

## Decision 9: bin/obj Folder Cleanup

**Decision**: No root-level `bin/` or `obj/` folders exist in this repository. The existing `.gitignore` already excludes standard .NET build output directories. No cleanup action is required at the repository root. Individual project `bin/` and `obj/` folders are correctly ignored.

**Action**: Verify `.gitignore` has entries for `**/bin/` and `**/obj/` to ensure all nested project build outputs are covered. If missing, add them. No file deletion required.

---

## Decision 10: Admin Frontend Architecture

**Decision**: Add an `Admin/` page group under `frontend/src/pages/Admin/`. Gate the entire route group in `router.tsx` with an `AdminGuard` component that checks `AuthContext` for the Administrator role. Use an `AdminDashboard.tsx` shell with a fixed sidebar (Users, Owners, Analytics, Feedback, Reports). Debounced search via a `useDebounce(value, 300)` hook in `frontend/src/hooks/`. All styles in `admin.scss` using existing SCSS design tokens.

**Debounce**: `useDebounce<T>(value: T, delay: number): T` — standard React hook; returns the value only after `delay` ms of inactivity. Used in the search input `onChange` handler.

**Notifications**: Reuse the existing `ToastContext` / Toast component already present in the frontend for all admin action feedback.

**Placeholder sections**: `AdminPlaceholderPage.tsx` receives a `sectionName` prop and renders a styled "Coming Soon" card. Reused for Analytics, Feedback, Reports.

**Alternatives Considered**:
- Separate admin SPA — violates assumption in spec that admin panel is within the existing app.
- Third-party admin UI library (e.g., Ant Design, Material UI) — forbidden by Constitution Principle VI.
