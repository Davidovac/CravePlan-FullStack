# Tasks: CravePlan — User Roles, Customer Entity & Auth Pages

**Input**: Design documents from `/specs/004-user-roles-auth/`
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅, quickstart.md ✅

**Tests**: Backend tests are mandatory per Constitution Principle III. No frontend test tasks are included.

**Organization**: Tasks are grouped by user story (US1 = Registration, US2 = Login, US3 = Customer CRUD) following priority order from spec.md.

## Format: `[ID] [P?] [Story?] Description with file path`

- **[P]**: Can run in parallel (operates on a different file; no dependency on an incomplete preceding task)
- **[Story]**: Which user story this task belongs to
- No [Story] label = Setup or Foundational phase task

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Add all new packages and the one shared constant so every subsequent task can reference them.

- [X] T001 Update `backend/Directory.Packages.props` — add `Microsoft.AspNetCore.Identity.EntityFrameworkCore 9.0.3`, `Microsoft.AspNetCore.Authentication.JwtBearer 9.0.3`, `Microsoft.EntityFrameworkCore 9.0.3`, `Microsoft.EntityFrameworkCore.Design 9.0.3`, `Npgsql.EntityFrameworkCore.PostgreSQL 9.0.3`, `NSubstitute 5.2.0`, `NSubstitute.Analyzers.CSharp 1.0.17`, `Microsoft.AspNetCore.Mvc.Testing 9.0.3`
- [X] T002 [P] Update `backend/src/CravePlan.Infrastructure/CravePlan.Infrastructure.csproj` — add `PackageReference` for `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL`
- [X] T003 [P] Update `backend/src/CravePlan.Api/CravePlan.Api.csproj` — add `PackageReference` for `Microsoft.AspNetCore.Authentication.JwtBearer`; add `ProjectReference` to `CravePlan.Application` and `CravePlan.Infrastructure`
- [X] T004 [P] Update `backend/src/CravePlan.Application/CravePlan.Application.csproj` — verify `ProjectReference` to `CravePlan.Domain` is present (already exists per scaffold)
- [X] T005 [P] Update test projects — add `PackageReference` for `NSubstitute` and `NSubstitute.Analyzers.CSharp` to `CravePlan.Application.Tests.csproj`; add `Microsoft.AspNetCore.Mvc.Testing` to `CravePlan.Api.Tests.csproj`; add `ProjectReference` entries so tests can reference the source projects
- [X] T006 [P] Create `backend/src/CravePlan.Application/Common/RoleNames.cs` — static class with `public const string Customer = "Customer"` and `public const string Administrator = "Administrator"`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core Identity + EF + JWT infrastructure. ALL user story phases depend on these tasks being complete before they begin.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [X] T007 [P] Create `backend/src/CravePlan.Infrastructure/Identity/ApplicationUser.cs` — empty class inheriting from `IdentityUser`; no custom fields in this iteration; namespace `CravePlan.Infrastructure.Identity`
- [X] T008 [P] Update `backend/src/CravePlan.Api/appsettings.json` — add `"ConnectionStrings": { "PostgreSQL": "" }`, `"Jwt": { "SecretKey": "", "Issuer": "craveplan", "Audience": "craveplan-spa", "ExpirationMinutes": 1440 }`, and `"Seeding": { "AdminPassword": "" }` sections (values left blank/placeholder for environment override)
- [X] T009 [P] Update `backend/src/CravePlan.Api/appsettings.Development.json` — add `ConnectionStrings.PostgreSQL` (local dev value), `Jwt.SecretKey` (dev-only 32+ char secret), `Jwt.ExpirationMinutes`, and `Seeding.AdminPassword` for the default dev admin user
- [X] T010 Create `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs` — class inheriting `IdentityDbContext<ApplicationUser>`; `DbSet<Customer> Customers`; `OnModelCreating` configures Customer entity: primary key on `Id`, unique index on `UserId`, required, and `HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade)` — depends on T007
- [X] T011 Create `backend/src/CravePlan.Infrastructure/Identity/IdentitySeeder.cs` — `IHostedService` implementation; creates `Customer` and `Administrator` roles if absent; creates admin user from `Seeding:AdminPassword` config and assigns `Administrator` role; fully idempotent — depends on T007
- [X] T012 Update `backend/src/CravePlan.Api/Program.cs` — wire: `AddDbContext<ApplicationDbContext>` with Npgsql; `AddIdentity<ApplicationUser, IdentityRole>` with EF stores and `RequireConfirmedEmail = false`; `AddAuthentication(JwtBearer)` with `OnMessageReceived` reading from `accessToken` cookie; `AddAuthorizationBuilder` with `AdminOnly` and `CustomerOnly` policies; `AddCors` with `SpaPolicy` allowing `http://localhost:5173` with credentials; `AddHostedService<IdentitySeeder>`; middleware order: `UseCors → UseAuthentication → UseAuthorization`; `AddControllers()` and `MapControllers()` — depends on T007, T008, T009, T010, T011
- [X] T013 Run EF Core migration from repo root — `dotnet ef migrations add InitialIdentityAndCustomer --project backend/src/CravePlan.Infrastructure --startup-project backend/src/CravePlan.Api --output-dir Data/Migrations` — depends on T010, T012

**Checkpoint**: Run `dotnet build backend/CravePlan.sln` — must compile with zero errors before continuing.

---

## Phase 3: User Story 1 — New User Registration (Priority: P1) 🎯 MVP

**Goal**: A new visitor can register an account, be immediately logged in (JWT cookie set), have the Customer role assigned, and have a linked Customer record created.

**Independent Test**: POST `/api/auth/register` with valid payload → 200 with JWT cookie; Customer record present in DB; user has Customer role in `AspNetUserRoles`. Register page visible at `/register` with working form.

### Backend Tests — User Story 1 (write first, then make them pass)

- [X] T014 [P] [US1] Write unit tests for `AuthService.RegisterAsync` in `backend/tests/CravePlan.Application.Tests/AuthServiceTests.cs` — cover: successful registration returns `Success=true` with token and role; password mismatch returns error; email already exists returns error; on success `ICustomerRepository.AddAsync` is called once; on success `IUserService.AssignRoleAsync` called with `RoleNames.Customer`
- [X] T015 [P] [US1] Write integration tests for `POST /api/auth/register` in `backend/tests/CravePlan.Api.Tests/AuthControllerTests.cs` — cover: valid payload returns 200 and sets `accessToken` cookie; mismatched passwords returns 400; duplicate email returns 400; empty fields return 422

### Domain — User Story 1

- [X] T016 [P] [US1] Create `backend/src/CravePlan.Domain/Entities/Customer.cs` — properties: `Guid Id`, `string UserId` (required), `DateTime CreatedAt` (UTC); constructor or factory sets `CreatedAt = DateTime.UtcNow`
- [X] T017 [P] [US1] Create `backend/src/CravePlan.Domain/Interfaces/ICustomerRepository.cs` — methods: `Task<Customer?> GetByIdAsync(Guid id)`, `Task<Customer?> GetByUserIdAsync(string userId)`, `Task<IReadOnlyList<Customer>> GetAllAsync()`, `Task<Customer> AddAsync(Customer customer)`, `Task UpdateAsync(Customer customer)`, `Task DeleteAsync(Guid id)`
- [X] T018 [P] [US1] Create `backend/src/CravePlan.Domain/Interfaces/IUserService.cs` — methods: `Task<(bool Success, string? UserId, IEnumerable<string>? Errors)> RegisterAsync(string email, string password)`, `Task<(bool Success, string? UserId, string? Role, string? Error)> ValidateLoginAsync(string email, string password)`, `Task AssignRoleAsync(string userId, string roleName)`
- [X] T019 [P] [US1] Create `backend/src/CravePlan.Domain/Interfaces/ITokenService.cs` — method: `string GenerateToken(string userId, string email, string role)`

### Application Layer — User Story 1

- [X] T020 [P] [US1] Create `backend/src/CravePlan.Application/DTOs/Auth/RegisterRequestDto.cs` — properties: `string Email`, `string Password`, `string ConfirmPassword`; `[Required]` and `[EmailAddress]` data annotations
- [X] T021 [P] [US1] Create `backend/src/CravePlan.Application/DTOs/Auth/AuthResultDto.cs` — properties: `bool Success`, `string? UserId`, `string? Email`, `string? Role`, `string? Token`, `IEnumerable<string>? Errors`
- [X] T022 [P] [US1] Create `backend/src/CravePlan.Application/Interfaces/IAuthService.cs` — methods: `Task<AuthResultDto> RegisterAsync(RegisterRequestDto dto)`, `Task<AuthResultDto> LoginAsync(LoginRequestDto dto)`
- [X] T023 [US1] Create `backend/src/CravePlan.Application/Services/AuthService.cs` — implements `IAuthService`; inject `IUserService`, `ITokenService`, `ICustomerRepository`; `RegisterAsync`: validate password match → call `IUserService.RegisterAsync` → assign Customer role → create Customer record → generate token → return `AuthResultDto` — depends on T016, T017, T018, T019, T020, T021, T022, T006

### Infrastructure — User Story 1

- [X] T024 [P] [US1] Create `backend/src/CravePlan.Infrastructure/Identity/IdentityUserService.cs` — implements `IUserService`; inject `UserManager<ApplicationUser>` and `RoleManager<IdentityRole>`; `RegisterAsync` creates user with `EmailConfirmed = true`; `ValidateLoginAsync` uses `CheckPasswordSignInAsync`; `AssignRoleAsync` calls `UserManager.AddToRoleAsync` — depends on T007, T018
- [X] T025 [P] [US1] Create `backend/src/CravePlan.Infrastructure/Identity/JwtTokenService.cs` — implements `ITokenService`; read `Jwt` config section; build `SecurityTokenDescriptor` with `userId`, `email`, `role` claims and configured expiry; sign with `SymmetricSecurityKey`; return compact serialized token — depends on T019
- [X] T026 [US1] Create `backend/src/CravePlan.Infrastructure/Data/Repositories/CustomerRepository.cs` — implements `ICustomerRepository`; inject `ApplicationDbContext`; all methods use EF Core async operations; `AddAsync` calls `SaveChangesAsync` — depends on T016, T017, T010

### API Layer — User Story 1

- [X] T027 [US1] Create `backend/src/CravePlan.Api/Controllers/AuthController.cs` — `[ApiController][Route("api/auth")]`; inject `IAuthService`; `RegisterAsync` action: call `authService.RegisterAsync(dto)` → on success set `accessToken` httpOnly Secure SameSite=Strict cookie and return 200 with userId/email/role → on failure return 400 with errors; `Logout` action: expire `accessToken` cookie and return 200 — depends on T022, T023
- [X] T028 [US1] Register services in `backend/src/CravePlan.Api/Program.cs` DI container — `AddScoped<IAuthService, AuthService>`, `AddScoped<IUserService, IdentityUserService>`, `AddScoped<ITokenService, JwtTokenService>`, `AddScoped<ICustomerRepository, CustomerRepository>` — depends on T023, T024, T025, T026, T027, T012

### Frontend — User Story 1

- [X] T029 [P] [US1] Create `frontend/src/services/authService.ts` — export typed functions: `registerUser(payload)`, `loginUser(payload)`, `logoutUser()`; all use `fetch` with `credentials: 'include'` and `Content-Type: application/json`; on non-OK response parse `{ errors }` and throw; TypeScript interfaces: `RegisterPayload`, `LoginPayload`, `AuthResponse`, `AuthError`
- [X] T030 [US1] Create `frontend/src/pages/Register/RegisterPage.tsx` and `frontend/src/pages/Register/RegisterPage.module.scss` — three controlled inputs (email, password, confirmPassword) with `useState`; client-side password mismatch check on submit/blur without clearing other fields; call `authService.registerUser()`; on success `navigate('/')`; on error show inline message; submit button disabled during in-flight request; "Already have an account?" link to `/login`; SCSS: `$color-background` page, `$color-surface` card with `$shadow-card` and `$radius-card`, `$color-primary` CTA button, responsive — depends on T029
- [X] T031 [US1] Add `/register` route to `frontend/src/router.tsx` — import `RegisterPage` and add `{ path: '/register', element: <RegisterPage /> }` entry — depends on T030

**Checkpoint**: Register at `/register` with valid credentials → redirected to `/`; Customer record in DB; Customer role assigned; JWT httpOnly cookie present.

---

## Phase 4: User Story 2 — User Login (Priority: P2)

**Goal**: An existing user can log in via `/login` with email + password. The page shows a "Don't have an account?" link. On success the JWT cookie is set and the user is redirected to `/`.

**Independent Test**: POST `/api/auth/login` with registered credentials → 200 with JWT cookie. Invalid credentials → 401 generic error. Login page shows "Don't have an account?" link navigating to `/register`.

### Backend Tests — User Story 2

- [X] T032 [P] [US2] Write unit tests for `AuthService.LoginAsync` added to `backend/tests/CravePlan.Application.Tests/AuthServiceTests.cs` — cover: valid credentials return `Success=true` and token; invalid credentials return `Success=false` with generic error message (no user-enumeration detail)
- [X] T033 [P] [US2] Write integration tests for `POST /api/auth/login` added to `backend/tests/CravePlan.Api.Tests/AuthControllerTests.cs` — cover: valid credentials return 200 with `accessToken` cookie set; wrong password returns 401; non-existent email returns 401; empty fields return 422; `POST /api/auth/logout` clears cookie

### Application Layer — User Story 2

- [X] T034 [P] [US2] Create `backend/src/CravePlan.Application/DTOs/Auth/LoginRequestDto.cs` — properties: `string Email`, `string Password`; `[Required]` and `[EmailAddress]` annotations
- [X] T035 [US2] Add `LoginAsync` implementation to `backend/src/CravePlan.Application/Services/AuthService.cs` — call `IUserService.ValidateLoginAsync(dto.Email, dto.Password)`; on success generate token and return `AuthResultDto`; on failure return generic error "Invalid email or password." — depends on T034, T023

### API Layer — User Story 2

- [X] T036 [US2] Add `Login` action to `backend/src/CravePlan.Api/Controllers/AuthController.cs` — `[HttpPost("login")]`; call `authService.LoginAsync(dto)` → on success set cookie and return 200 → on failure return 401 with generic error — depends on T035

### Frontend — User Story 2

- [X] T037 [P] [US2] Create `frontend/src/pages/Login/LoginPage.module.scss` — styles for the login form card: same visual style as `RegisterPage.module.scss` (`$color-background` page, `$color-surface` card, `$shadow-card`, `$radius-card`, `$color-primary` CTA, responsive)
- [X] T038 [US2] Replace stub `frontend/src/pages/Login/LoginPage.tsx` with complete implementation — two controlled inputs (email, password) with `useState`; call `authService.loginUser()`; on success `navigate('/')`; on error show generic inline message "Invalid email or password."; submit button disabled during in-flight request; low-prominence "Don't have an account?" text link navigating to `/register`; apply `LoginPage.module.scss` — depends on T029, T037

**Checkpoint**: Log in at `/login` with registered credentials → redirected to `/`; wrong credentials show generic error message; "Don't have an account?" link navigates to `/register`.

---

## Phase 5: User Story 3 — Customer Entity & Admin CRUD (Priority: P3)

**Goal**: Administrator can list, create, read, update, and delete Customer records via the API. Authorization gates all operations to the Administrator role.

**Independent Test**: With an admin JWT cookie, `GET /api/customers` returns 200 list; `POST /api/customers` creates record; `PUT /api/customers/{id}` and `DELETE /api/customers/{id}` work. Unauthorized calls return 401/403.

### Backend Tests — User Story 3

- [X] T039 [P] [US3] Write unit tests for `CustomerService` in `backend/tests/CravePlan.Application.Tests/CustomerServiceTests.cs` — cover: `GetAllAsync` delegates to repository; `GetByIdAsync` returns mapped DTO on found / null on missing; `UpdateAsync` calls repository and returns updated DTO; `DeleteAsync` calls repository and returns true on success / false when not found
- [X] T040 [P] [US3] Write integration tests for `GET/POST/PUT/DELETE /api/customers` in `backend/tests/CravePlan.Api.Tests/CustomersControllerTests.cs` — cover: unauthenticated caller → 401; Customer-role caller → 403; Administrator-role caller → 200/201/204; `GET /api/customers/{id}` with non-existent ID → 404

### Application Layer — User Story 3

- [X] T041 [P] [US3] Create `backend/src/CravePlan.Application/DTOs/Customers/CustomerDto.cs` — properties: `Guid Id`, `string UserId`, `DateTime CreatedAt`
- [X] T042 [P] [US3] Create `backend/src/CravePlan.Application/DTOs/Customers/UpdateCustomerDto.cs` — empty placeholder record (no updatable fields in this iteration); include an XML doc comment explaining this will be extended in future features
- [X] T043 [P] [US3] Create `backend/src/CravePlan.Application/Interfaces/ICustomerService.cs` — methods: `Task<IReadOnlyList<CustomerDto>> GetAllAsync()`, `Task<CustomerDto?> GetByIdAsync(Guid id)`, `Task<CustomerDto?> GetByUserIdAsync(string userId)`, `Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto)`, `Task<bool> DeleteAsync(Guid id)`
- [X] T044 [US3] Create `backend/src/CravePlan.Application/Services/CustomerService.cs` — implements `ICustomerService`; inject `ICustomerRepository`; map `Customer` → `CustomerDto`; `UpdateAsync` returns current DTO since no fields change yet; `DeleteAsync` returns false if not found — depends on T041, T042, T043, T017, T016

### API Layer — User Story 3

- [X] T045 [US3] Create `backend/src/CravePlan.Api/Controllers/CustomersController.cs` — `[ApiController][Route("api/customers")][Authorize(Policy = "AdminOnly")]`; inject `ICustomerService`; actions: `GetAll`, `GetById` (404 if null), `Create` (201 with location), `Update` (404 if null), `Delete` (204 or 404) — depends on T043, T044
- [X] T046 [US3] Register `CustomerService` in `backend/src/CravePlan.Api/Program.cs` DI — add `AddScoped<ICustomerService, CustomerService>` — depends on T044, T045

**Checkpoint**: Admin can perform all CRUD operations on `/api/customers`. Customer-role and anonymous callers are rejected with 403/401 respectively.

---

## Phase 6: Polish & Cross-Cutting Concerns

- [ ] T047 [P] Apply EF Core database update — run `dotnet ef database update --project backend/src/CravePlan.Infrastructure --startup-project backend/src/CravePlan.Api` to apply the `InitialIdentityAndCustomer` migration to the dev database — depends on T013, T028
- [X] T048 Run full backend test suite — `dotnet test backend/CravePlan.sln` — verify all unit and integration tests pass with no failures; fix any failures before marking complete — depends on T028, T046
- [ ] T049 [P] Validate end-to-end flow per `quickstart.md` — register a new user, verify Customer record + role in DB, log in, test admin login, call Customer CRUD endpoints with admin token, confirm 403 for non-admin — depends on T047, T048

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 — Setup**: No dependencies — start immediately; all tasks except T001 are parallelizable
- **Phase 2 — Foundational**: Depends on Phase 1; T007–T009 can run in parallel; T010–T012 execute sequentially after them
- **Phase 3 — US1 (P1)**: Depends on Phase 2 completion; domain/DTO/interface tasks are parallelizable; service and infrastructure tasks after them; API and DI wiring last; frontend tasks (T029–T031) can be done alongside backend
- **Phase 4 — US2 (P2)**: Depends on Phase 2 completion; reuses `AuthService` and `AuthController` from Phase 3; frontend tasks depend only on `authService.ts` (T029)
- **Phase 5 — US3 (P3)**: Depends on Phase 2 + T016/T017/T026 from Phase 3 (Customer entity + Repository); otherwise independent of US2
- **Phase 6 — Polish**: Depends on all phases complete

### User Story Dependency Map

```
Phase 1 (Setup)
    └─► Phase 2 (Foundational)
            ├─► Phase 3 (US1 - Registration)  ◄── MVP: can demo independently
            ├─► Phase 4 (US2 - Login)          ◄── depends on AuthService from US1
            └─► Phase 5 (US3 - CRUD)           ◄── depends on Customer entity from US1
                                └─► Phase 6 (Polish)
```

### Parallel Opportunities Per Story

**Phase 3 — US1 highest parallelism**:
```
T014, T015 (tests)
T016, T017, T018, T019 (domain interfaces — all parallel)
T020, T021, T022, T029 (DTOs + service interface + frontend service — all parallel)
T023 (AuthService — after above)
T024, T025, T026 (infra implementations — parallel after domain)
T027 → T028 → T030 → T031 (api + DI + frontend page + route — sequential)
```

**Phase 4 — US2**:
```
T032, T033, T034, T037 (tests + DTO + SCSS — all parallel)
T035 (add LoginAsync to AuthService — after T034)
T036 (add Login to controller — after T035)
T038 (complete LoginPage.tsx — after T037 + T029)
```

**Phase 5 — US3**:
```
T039, T040, T041, T042, T043 (tests + DTOs + interface — all parallel)
T044 (CustomerService — after DTOs + interface)
T045, T046 (controller + DI — after T044)
```

---

## Implementation Strategy

**Suggested MVP scope**: Phase 1 + Phase 2 + Phase 3 (US1 only). This delivers: working registration, JWT cookie auth, Customer record + role assignment, and the Register page — a complete, demonstrable auth slice.

**Phase 4 (US2 - Login)** requires only a few incremental tasks on top of US1 infrastructure and should follow immediately.

**Phase 5 (US3 - CRUD)** is the most self-contained backend phase and can be developed in parallel with Phase 4 once the Customer entity and repository from Phase 3 exist.

**Total task count**: 49 tasks

| Phase | Tasks | Notes |
|---|---|---|
| Phase 1 — Setup | T001–T006 | 6 tasks; 5 parallelizable |
| Phase 2 — Foundational | T007–T013 | 7 tasks; first 3 parallelizable |
| Phase 3 — US1 Registration | T014–T031 | 18 tasks; ~12 parallelizable |
| Phase 4 — US2 Login | T032–T038 | 7 tasks; 4 parallelizable |
| Phase 5 — US3 Customer CRUD | T039–T046 | 8 tasks; 5 parallelizable |
| Phase 6 — Polish | T047–T049 | 3 tasks; 1 parallelizable |
