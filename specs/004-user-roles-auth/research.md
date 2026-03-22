# Research: CravePlan — User Roles, Customer Entity & Auth Pages

**Branch**: `004-user-roles-auth` | **Date**: 2026-03-22  
**Status**: Complete — all NEEDS CLARIFICATION items resolved

---

## Decision 1: Authentication Mechanism (JWT vs Cookie vs Session)

**Decision**: JWT Bearer token issued into an **httpOnly, Secure, SameSite=Strict cookie**

**Rationale**: The React SPA and the API share the same origin in production (served by the API project via SPA proxy). Placing the JWT in an httpOnly cookie provides XSS immunity (JavaScript cannot read the token), eliminates the need for manual Authorization header management in the frontend, and retains cross-origin flexibility for future mobile clients. SameSite=Strict gives inherent CSRF protection without a separate anti-forgery token.

**Alternatives considered**:
- **localStorage + Authorization header**: Not chosen — exposure to XSS attacks violates the security posture expected of a bookings platform handling user data.
- **Pure ASP.NET Core session cookie**: Not chosen — sessions are server-side state and do not support future mobile or cross-origin scenarios. JWT is stateless and scales horizontally.
- **Third-party auth provider (OAuth2/OIDC)**: Not chosen — out of scope; the spec explicitly defers email confirmation and third-party identity. Standard email+password is sufficient for this iteration.

**Security details**:
- Token expiry: configurable via `appsettings.json` (`Jwt:ExpirationMinutes`), default 1440 min (24 h)
- Refresh tokens: **out of scope for this iteration** — no acceptance scenario requires them; can be added in a future feature
- Backend reads the JWT from the `accessToken` cookie via `JwtBearerEvents.OnMessageReceived`

---

## Decision 2: NuGet Packages (new additions to the solution)

**Decision**: The following packages are added, all version-pinned in `Directory.Packages.props` per Constitution Principle VII:

| Package | Version | Why |
|---|---|---|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | `9.0.3` | Identity with EF Core storage |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `9.0.3` | JWT Bearer auth scheme |
| `Microsoft.EntityFrameworkCore` | `9.0.3` | EF Core base |
| `Microsoft.EntityFrameworkCore.Design` | `9.0.3` | Migrations tooling (Infrastructure) |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `9.0.3` | PostgreSQL EF Core provider |
| `NSubstitute` | `5.2.0` | Mocking in tests |
| `NSubstitute.Analyzers.CSharp` | `1.0.17` | NSubstitute usage analysis |
| `Microsoft.AspNetCore.Mvc.Testing` | `9.0.3` | Integration test WebApplicationFactory |

**Alternatives considered**:
- `Moq`: Not chosen — NSubstitute is listed in the constitution's technology stack table and is already the approved mocking library.
- `Microsoft.IdentityModel.Tokens` (separate): Not needed as a direct reference; `JwtBearer` pulls it transitively.
- `Swashbuckle` / `OpenAPI`: Deferred — not required by the spec; can be added in a future infrastructure feature.

---

## Decision 3: ApplicationUser Placement

**Decision**: `ApplicationUser` (a class inheriting `IdentityUser`) is placed in **CravePlan.Infrastructure**, not in Domain.

**Rationale**: `IdentityUser` is defined in `Microsoft.AspNetCore.Identity.EntityFrameworkCore`. If `ApplicationUser` lived in the Domain project, Domain would gain an external dependency — a direct violation of Constitution Principle II ("Domain project: … zero external dependencies"). Infrastructure already depends on Domain; placing `ApplicationUser` in Infrastructure keeps the dependency graph clean.

The Domain's `Customer` entity references the user via a plain `string UserId` property (matching `IdentityUser.Id`). The EF Core navigation relationship (`HasOne<ApplicationUser>()`) is configured exclusively in Infrastructure's fluent configuration, never referenced from Domain.

**Alternatives considered**:
- **ApplicationUser in Domain**: Rejected — would require Domain to reference Identity packages.
- **ApplicationUser in Application**: Rejected — Application should not hold infrastructure-tier classes.

---

## Decision 4: Administrator Role Seeding Pattern

**Decision**: `IHostedService` implementation (`IdentitySeeder`) registered in the API project at startup.

**Rationale**: The seeder runs once when the application starts, is idempotent (checks before creating), and can be easily mocked or replaced in integration tests. It does not rely on migration-embedded seed data, which becomes brittle under schema changes.

**What it seeds**:
1. `Customer` role (required for self-registered users)
2. `Administrator` role (required for protected management endpoints)
3. A default admin user (`admin@craveplan.com`) with a password from configuration — password is **not hardcoded** and is read from `appsettings.json` / environment variables

**Alternatives considered**:
- **`OnModelCreating` HasData**: Not chosen — EF seed data is embedded in migrations and cannot depend on services (UserManager, password hasher). It also creates coupling between migrations and domain constants.
- **Manual SQL migration script**: Not chosen — breaks the clean ORM abstraction; harder to test.

---

## Decision 5: Customer Entity Modeling (FK relationship)

**Decision**: `Customer` domain entity holds a `string UserId` property only. No navigation property to `ApplicationUser` in the Domain layer.

**Rationale**: As established in Decision 3, `ApplicationUser` lives in Infrastructure. Having a Domain entity directly reference an Infrastructure class would invert the dependency direction. EF Core fully supports configuring a relationship to a type not present as a CLR navigation property (`HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.UserId)`).

**Initial Customer fields**:
- `Guid Id` — surrogate primary key
- `string UserId` — FK to `IdentityUser.Id`, required, unique (1:1 with User for now)
- `DateTime CreatedAt` — UTC audit timestamp

The entity is intentionally minimal. All future domain attributes (reservations, preferences, loyalty) are added by subsequent feature specs.

**Alternatives considered**:
- **Navigation property `ApplicationUser User` in Customer (Domain)**: Rejected — violates dependency direction rule.
- **Using `ApplicationUser.Id` typed as `Guid`**: Not chosen — `IdentityUser.Id` defaults to `string`; changing it requires overriding the generic type parameter (`IdentityUser<Guid>`) and re-generating Identity migrations. Deferred to a future architectural decision.

---

## Decision 6: `MapIdentityApi` vs Custom Auth Controller

**Decision**: **Custom `AuthController`** with explicit Register and Login endpoints.

**Rationale**: The spec requires registration to trigger two side effects: Customer role assignment and Customer record creation. `MapIdentityApi<T>()` auto-maps endpoints but provides no hook for these side effects without overriding internal plumbing. A custom controller calling an `IAuthService` from the Application layer is explicit, testable, and correctly follows the layered architecture.

**Alternatives considered**:
- **`MapIdentityApi` with `IUserClaimsPrincipalFactory` override**: Too invasive; hides logic in framework hooks rather than explicit service calls.
- **Minimal API endpoints (non-controller)**: Both approaches are valid; Controllers are chosen for consistency since all future CRUD endpoints will also use Controllers.

---

## Decision 7: Frontend Form Handling

**Decision**: Native React `useState` for form state and validation. No external form library.

**Rationale**: Constitution Principle VII prohibits new dependencies unless the need cannot be met by existing ones. React's built-in controlled-component pattern is fully sufficient for two-field login and three-field registration forms. Password mismatch validation is a single comparison — no schema library required.

**Alternatives considered**:
- **React Hook Form**: Rejected — introduces an external dependency for a problem that native React already solves; would violate Principle VII.
- **Formik**: Rejected — same reason.

---

## Decision 8: Refresh Tokens

**Decision**: **Out of scope for this iteration.**

**Rationale**: No acceptance scenario in the spec requires refresh token rotation. A single JWT with a configurable 24-hour expiry satisfies all stated success criteria. Adding refresh token infrastructure without a spec requirement would violate the project's "avoid over-engineering" constraint.

The token expiry is configuration-driven (`Jwt:ExpirationMinutes`) so a future feature can reduce it and add a refresh endpoint without changing the token issuance code.

---

## Summary: All Unknowns Resolved

| Unknown | Resolution |
|---|---|
| Auth mechanism for SPA | JWT in httpOnly cookie |
| NuGet packages & versions | See Decision 2 table |
| ApplicationUser placement | Infrastructure project |
| Admin seeding | IHostedService (IdentitySeeder) |
| Customer FK to User | `string UserId` in Domain; navigation in Infrastructure EF config |
| Custom controller vs MapIdentityApi | Custom AuthController |
| Frontend form library | Native React useState |
| Refresh tokens | Out of scope; single token, configurable expiry |
