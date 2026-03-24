# Research: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow`  
**Date**: 2026-03-23  
**Status**: Complete — no NEEDS CLARIFICATION markers remain

---

## Topic 1: HTTP Client Strategy — fetch vs axios

### Context

The existing `authService.ts` is a hand-rolled wrapper around the browser-native `fetch` API. It manually sets `credentials: "include"`, `Content-Type: application/json`, handles 204 edge cases, catches HTTP errors that `fetch` does not throw, and parses the error body into `{ errors: string[] }`. Every new API call file would need to repeat this setup or import shared utilities.

The user explicitly asked to "switch to axios."

### Decision: Use axios with a configured instance

**Package**: `axios` (latest stable, e.g. `^1.7.x`)

**Configuration**: A single exported `apiClient` created via `axios.create({ baseURL: '/api', withCredentials: true })`. A response interceptor normalises all error responses into `{ errors: string[] }` matching the existing contract.

### Rationale

| Concern | fetch (manual wrapper) | axios instance |
|---|---|---|
| Credential attachment | Must set `credentials: 'include'` per call or in wrapper | Set `withCredentials: true` once on instance; inherited by all calls |
| Error throwing | Non-2xx responses resolve (not reject); must check `response.ok` | Non-2xx responses automatically throw; instance interceptor handles shape |
| JSON serialization | Must call `JSON.stringify(body)` and set header manually | Automatic for object bodies |
| 204 handling | Must check `response.status === 204` manually | Automatic; returns `undefined` for no-content responses |
| Cancellation / timeout | AbortController boilerplate | Native `signal` + `timeout` config option |
| Future interceptors | Re-implement as middleware higher-order functions | First-class `interceptors.request/response` API |

The bespoke `fetch` wrapper in `authService.ts` already duplicates 80% of what axios provides. Any additional API module would duplicate it again.

### Constitution Compliance

Principle VII: "The need MUST NOT be met by existing dependencies or the standard library." The standard library (`fetch`) does not provide instance-level configuration, automatic error throwing, or interceptors. The custom wrapper does not count as an "existing dependency" (it is application code, not a versioned package).

Principle I caveat: No existing npm package in `package.json` covers HTTP communication — this is a net-new capability, not a replacement for an equivalent library.

### Version pinning

`axios` will be added to `dependencies` in `frontend/package.json`. No backend NuGet packages are required.

### Alternatives considered

- **`ky`** — Similar API to axios but smaller bundle; rejected because axios has broader ecosystem familiarity and is the user's explicit choice.
- **Enhanced fetch wrapper** — Continuing to build on the existing `authService.ts` helper; rejected because it requires manual reimplementation of interceptor patterns and is not extensible as API surface grows.
- **React Query / TanStack Query** — Full server-state management library; rejected as out-of-scope for this feature (the spec requires HTTP client migration, not state management adoption).

---

## Topic 2: Determining Authentication State on Header Load

### Context

The auth cookie is `HttpOnly` — JavaScript cannot read it. The header needs to know whether the user is currently authenticated when the page loads. No `/api/auth/me` endpoint currently exists.

### Decision: Add `GET /api/auth/me` endpoint; hydrate via `AuthContext` at app root

**Endpoint**: `GET /api/auth/me`  
**Auth**: `[Authorize]` — ASP.NET Core returns `401 Unauthorized` automatically for unauthenticated calls  
**Response (200)**: `{ userId, email, role }`  
**Response (401)**: no body — client treats 401 as "not logged in"  
**Implementation**: Controller reads claims from `HttpContext.User` — zero database calls; sub-100ms p95.

**Client pattern**: A `React.createContext`-based `AuthProvider` wraps `RouterProvider` in `App.tsx`. On mount, it calls `getCurrentUser()` from `authService.ts` (which calls `/api/auth/me`). While the check is in-flight, `isLoading: true` prevents the header from flashing between states. On resolution, `user` is set to the response object or `null`. Pages that complete login/register call `setUser()` on the context rather than re-fetching.

### Rationale

- The JWT is already validated by the ASP.NET Core middleware pipeline on every authenticated request — no extra work needed server-side.
- Reading claims from `HttpContext.User` is synchronous and allocation-free.
- A single context at the app root means all pages and components share the same auth state without prop-drilling or redundant fetches.
- Loading state prevents the FOUC (Flash of Unauthenticated Content) identified as an edge case in the spec.

### Alternatives considered

- **Dedicated `/api/auth/status` returning `{ isAuthenticated: bool }`** — rejected; less useful than returning user data (role, email) which pages will need anyway.
- **Per-component fetch on mount** — rejected; causes redundant network calls per page; does not share state.
- **Decode JWT from cookie client-side** — impossible; cookie is `HttpOnly`.
- **Persist user in `localStorage`** — rejected; spec explicitly scopes out "persisting identity across browser restarts"; also conflicts with the `HttpOnly` cookie trust model.

---

## Topic 3: Action Feedback — Replacing `alert()` with In-App Notifications

### Context

`RegisterPage.tsx` calls `window.alert("Account created successfully! You can now log in.")` on successful registration. `LoginPage.tsx` has no explicit success feedback — it navigates silently. The spec requires non-blocking, auto-dismissing notifications for register success, login success, and logout success, with error notifications for all failures.

### Decision: Custom Context-based Toast system using SCSS design tokens

**Pattern**: `ToastProvider` (context + state), `useToast()` hook, `ToastContainer` (renders active toasts), `ToastItem` (single notification).

**Positioning**: Fixed bottom-right overlay, above page content (z-index above header).  
**Stacking**: Newest toast appended visually below older ones; max 5 simultaneous.  
**Auto-dismiss**: Each toast sets a `setTimeout` for 5 000 ms; clears on unmount.  
**Animation**: `slideIn` (50ms) and `fadeOut` (200ms) keyframes — purposeful feedback, meets Constitution Principle VI (subtle and purposeful).  
**Types**:
- `success` — left border accent `$color-accent`; checkmark icon inline SVG
- `error` — left border accent `$color-primary`; ✕ icon inline SVG

**Notification triggers**:
| Event | Type | Message |
|---|---|---|
| Register success | success | "Account created! You can now sign in." |
| Login success | success | "Welcome back — you are now signed in." |
| Logout success | success | "You have been signed out." |
| Any auth failure | error | First error from `{ errors: string[] }` response |

**`alert()` removal**: The `alert()` call in `RegisterPage.tsx` is removed in full. No other `alert()` / `confirm()` / `prompt()` calls exist in the codebase.

### Rationale

Principle VI: custom SCSS components are preferred over third-party UI libraries. A toast system is ~4 files and ~150 lines of code — well within the "above minimal, below complex" directive. The pattern (context + hook + container) is idiomatic React and aligns with the existing patterns in the codebase (e.g., Header's own context-like state management).

### Alternatives considered

- **`react-hot-toast`** — lightweight; rejected because Constitution Principle VI forbids third-party UI component libraries without explicit approval.
- **`react-toastify`** — mature; rejected for same reason plus it brings its own CSS reset that conflicts with the project's SCSS design tokens.
- **Inline form messages only** — already exists for errors; insufficient for cross-page success feedback (e.g., register success must survive navigation to `/login`).
- **URL query string feedback flag** (`/login?registered=true`) — viable fallback; rejected because it leaks state into the URL and is less extensible.

---

## Topic 4: Unit of Work + Generic Repository Pattern

### Context

Currently each repository method (`AddAsync`, `UpdateAsync`, `DeleteAsync`) calls `_dbContext.SaveChangesAsync()` individually. This means:
1. No way to group multiple writes atomically across a request.
2. Duplicated save logic in every repository method.
3. Services inject repositories directly — testing requires mocking each repository independently.

`AuthService` injects `ICustomerRepository`.  
`CustomerService` injects `ICustomerRepository`.

### Decision: `IGenericRepository<T>` in Domain + `IUnitOfWork` in Domain; `GenericRepository<T>` + `UnitOfWork` in Infrastructure

**`IGenericRepository<T>` (Domain)**:
```
GetByIdAsync(Guid id)   → Task<T?>
GetAllAsync()           → Task<IReadOnlyList<T>>
AddAsync(T entity)      → Task<T>
UpdateAsync(T entity)   → Task
DeleteAsync(Guid id)    → Task
```
No `SaveChangesAsync` — all writes are staged in the EF Core change tracker.

**`ICustomerRepository` (Domain)** — extends `IGenericRepository<Customer>`:
```
GetByUserIdAsync(string userId) → Task<Customer?>
```
Entity-specific query method is the only addition.

**`IUnitOfWork` (Domain)**:
```
Customers  → ICustomerRepository
CommitAsync() → Task
```

**`GenericRepository<T>` (Infrastructure)** — implements `IGenericRepository<T>` against `ApplicationDbContext`. No `SaveChangesAsync` calls.

**`CustomerRepository` (Infrastructure)** — extends `GenericRepository<Customer>`, implements `ICustomerRepository`, adds `GetByUserIdAsync`.

**`UnitOfWork` (Infrastructure)** — holds `ApplicationDbContext`; creates/exposes `CustomerRepository`; implements `CommitAsync()` via `_dbContext.SaveChangesAsync()`.

**Service changes**:
- `AuthService`: inject `IUnitOfWork`; call `_unitOfWork.Customers.AddAsync(...)`; call `await _unitOfWork.CommitAsync()` after writes.
- `CustomerService`: inject `IUnitOfWork`; replace `_customerRepository.*` with `_unitOfWork.Customers.*`; call `await _unitOfWork.CommitAsync()` after writes.

**Test changes**:
- Mock `IUnitOfWork`; wire up `_unitOfWork.Customers.Returns(mockCustomerRepository)`.
- No semantic change to what is tested — the mock still verifies `AddAsync`, `UpdateAsync`, etc. were called.

**DI registration** (Program.cs):
```
Remove:  AddScoped<ICustomerRepository, CustomerRepository>()
Add:     AddScoped<IUnitOfWork, UnitOfWork>()
```
`UnitOfWork` constructs its own `CustomerRepository` internally using the injected `ApplicationDbContext`.

### Rationale

- Constitution Principle V: "Repository interfaces MUST expose no ORM-specific or database-specific types." The `IGenericRepository<T>` interface is plain .NET; no EF types.
- Constitution Principle V: "All data access MUST go through repository interfaces defined in the Domain layer." `IUnitOfWork` and `IGenericRepository<T>` in Domain satisfies this.
- Atomic commits: a future feature with two write steps (e.g., create booking + decrement table capacity) can call both without committing between them.
- Reduced per-method boilerplate: `SaveChangesAsync` is called once, in `UnitOfWork.CommitAsync`, not once per repository method.

### Alternatives considered

- **Keep current pattern, extract shared `SaveChanges` helper** — does not enable atomic multi-step writes; still duplicated per repository.
- **MediatR + CQRS pipeline** — would provide a clean commit point at the end of every command handler; rejected as a much larger architectural change not requested in this iteration.
- **EF Core's built-in `DbContext` as implicit UoW** — valid pattern; rejected because it leaks EF types into Application layer and breaks the Database Abstraction principle.
- **`IUnitOfWork` in Application instead of Domain** — debatable; placed in Domain because it coordinates repository interfaces which are Domain concerns and has no Application-layer dependencies.
