# Tasks: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Input**: Design documents from `/specs/005-axios-auth-feedback-uow/`
**Prerequisites**: plan.md ✅ · spec.md ✅ · research.md ✅ · data-model.md ✅ · contracts/ ✅

**Tests**: Backend only per Constitution Principle III. Frontend test tasks are not created.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no cross-task dependency)
- **[Story]**: User story label (US1–US4, maps to spec.md priorities P1–P4)
- Exact file paths included in every task

---

## Phase 1: Setup

**Purpose**: Install the one new dependency required before any code changes.

- [x] T001 Add `axios` to `dependencies` and run `npm install` in `frontend/package.json`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Create the two building blocks every user story depends on — the backend session endpoint (US1 & US3 need it) and the axios client instance (US1, US2, US3 all call through it).

**⚠️ CRITICAL**: US1, US2, and US3 implementation tasks cannot start until T002 and T003 are complete.

- [x] T002 [P] Add `GET /api/auth/me` action to `backend/src/CravePlan.Api/Controllers/AuthController.cs` — decorated `[HttpGet("me")]` `[Authorize]`; reads `UserId`, `Email`, `Role` claims from `HttpContext.User`; returns `Ok(new { UserId, Email, Role })` with no DB call
- [x] T003 [P] Create `apiClient` axios instance (`baseURL: '/api'`, `withCredentials: true`) in `frontend/src/services/authService.ts`; add response interceptor that normalises all non-2xx responses to `{ errors: string[] }`; add `AuthSession` interface; add `getCurrentUser()` function calling `GET /api/auth/me`

**Checkpoint**: Backend session endpoint live + axios client wired — user story work can start.

---

## Phase 3: User Story 1 — Header Reflects Auth State on Load (Priority: P1) 🎯 MVP

**Goal**: Header reads session state from the server on every page load and toggles between a "Login" link and a "Logout" button accordingly. Clicking Logout terminates the server session, clears client state, and shows a toast.

**Independent Test**: Load the home page while already authenticated → header shows "Logout". Click it → server session is deleted, header shows "Login", success toast appears. Load the page without a session → header shows "Login" from the start. No `alert()` dialogs appear.

### Backend Tests for User Story 1

- [x] T010 [US1] Add integration tests for `GET /api/auth/me` to `backend/tests/CravePlan.Api.Tests/AuthControllerTests.cs`: (a) authenticated request returns `200` with `userId`, `email`, `role`; (b) unauthenticated request returns `401`

### Implementation for User Story 1

- [x] T004 [P] [US1] Create `AuthContext.tsx` in `frontend/src/contexts/AuthContext.tsx` — `AuthSession` type; `AuthContextValue` with `user`, `isLoading`, `setUser()`, `clearUser()`; `AuthProvider` that calls `getCurrentUser()` on mount and sets user or null; `useAuth()` hook that throws if used outside provider
- [x] T005 [P] [US1] Create `ToastContext.tsx` in `frontend/src/contexts/ToastContext.tsx` — `Toast` type (`id`, `type`, `message`); `ToastProvider` with `addToast()` that appends to queue (max 5); `useToast()` hook; expose queue state for `ToastContainer` (full UI implementation done in US2 Phase 4)
- [x] T006 [US1] Wrap `RouterProvider` with `AuthProvider` and `ToastProvider` (outer→inner: `ToastProvider` > `AuthProvider` > `RouterProvider`) in `frontend/src/App.tsx`
- [x] T007 [US1] Update `frontend/src/components/Header/Header.tsx`: remove `loginHref` prop; read `user` and `isLoading` from `useAuth()`; read `addToast` from `useToast()`; while `isLoading` render nothing in the auth slot; when `user === null` render `<Link to="/login" className={styles.loginLink}>Login</Link>`; when `user !== null` render `<button className={styles.logoutButton}>Logout</button>` whose click handler calls `logoutUser()`, then `clearUser()`, then `addToast('success', 'You have been signed out.')` on success or `addToast('error', message)` on failure
- [x] T008 [P] [US1] Add `.logoutButton` SCSS class to `frontend/src/components/Header/Header.module.scss` — mirrors `.loginLink` (same pill shape, dimensions, `$color-primary` background, `$color-surface` text, `font-weight: 600`, hover: `translateY(-1px)`)
- [x] T009 [P] [US1] Remove `loginHref="/login"` prop from `<Header>` call in `frontend/src/pages/Home/HomePage.tsx`; update `HeaderProps` import if needed

**Checkpoint**: Header auth-checking fully operational and independently testable.

---

## Phase 4: User Story 2 — Non-Blocking Action Feedback for Auth Events (Priority: P2)

**Goal**: All `alert()` calls removed. Register, login, and logout outcomes show typed in-app toast notifications that auto-dismiss within 5 seconds and stack without overlapping.

**Independent Test**: Complete a successful registration → green "Account created!" toast appears and auto-dismisses; no browser dialog. Submit invalid login credentials → red error toast appears and auto-dismisses; no browser dialog. Logout (already wired in US1) → green toast appears.

### Implementation for User Story 2

- [x] T011 [P] [US2] Create `ToastItem.tsx` in `frontend/src/components/Toast/ToastItem.tsx` — props: `toast: Toast`, `onDismiss(id): void`; renders left-border accent container (`$color-accent` for success, `$color-primary` for error), inline SVG icon, message text, close button; `useEffect` sets `setTimeout(onDismiss, TOAST_DURATION_MS)` with cleanup on unmount; applies `slideIn` / `fadeOut` CSS classes
- [x] T012 [P] [US2] Create `ToastItem.module.scss` in `frontend/src/components/Toast/ToastItem.module.scss` — `TOAST_DURATION_MS = 5000`; `.toastItem` base with `$color-surface` background, `$radius-card` border-radius, `$shadow-card`, 4px left border; `.success` variant: `$color-accent` border; `.error` variant: `$color-primary` border; `@keyframes slideIn` (translateX 100%→0, 150ms ease-out); `@keyframes fadeOut` (opacity 1→0, 200ms ease-in)
- [x] T013 [P] [US2] Create `ToastContainer.tsx` in `frontend/src/components/Toast/ToastContainer.tsx` — reads toast queue from a shared state prop or context; renders list of `ToastItem` components stacked with `gap: 0.5rem`; fixed bottom-right positioning with `1.5rem` margin; `z-index: 200` (above header's z-index 100)
- [x] T014 [US2] Complete `ToastProvider` implementation in `frontend/src/contexts/ToastContext.tsx` — add `removeToast(id)` internal handler; wire `ToastContainer` inside the provider's render output using the toast queue state; ensure `addToast` evicts oldest when queue exceeds 5
- [x] T015 [P] [US2] Update `frontend/src/pages/Register/RegisterPage.tsx` — remove `alert("Account created...")` call; import and call `useToast()`; on register success call `addToast('success', 'Account created! You can now sign in.')` before navigating to `/login`; on register failure call `addToast('error', getErrorMessage(error))` in addition to existing inline `setErrorMessage`
- [x] T016 [P] [US2] Update `frontend/src/pages/Login/LoginPage.tsx` — import and call `useToast()`; on login success call `addToast('success', 'Welcome back — you are now signed in.')` before navigating to `/`; on login failure call `addToast('error', getErrorMessage(error))` in addition to existing inline `setErrorMessage`

**Checkpoint**: All auth feedback delivered via in-app toasts; zero `alert()` calls remain in the codebase.

---

## Phase 5: User Story 3 — Complete Frontend HTTP Client Migration (Priority: P3)

**Goal**: The remaining `fetch`-based helper functions (`request()`, `parseError()`) are removed from `authService.ts`. `registerUser()`, `loginUser()`, and `logoutUser()` all use the `apiClient` axios instance created in T003.

**Independent Test**: Perform a registration and a login in the browser. Both succeed and return the expected user payload. Open DevTools → Network tab; confirm all requests to `/api/**` include credentials (`withCredentials`) and share the same request headers. No `fetch()` calls appear in network requests.

### Implementation for User Story 3

- [x] T017 [US3] Complete axios migration in `frontend/src/services/authService.ts` — rewrite `registerUser()`, `loginUser()`, `logoutUser()` to call `apiClient.post(...)` directly; remove the `request<TResponse>()` helper function and the `parseError()` helper function; confirm `AuthError` interface remains exported and unchanged; confirm all callers (`RegisterPage`, `LoginPage`, `Header`) still compile without modification

**Checkpoint**: `authService.ts` uses only `apiClient`; all HTTP communication through a single configured instance.

---

## Phase 6: User Story 4 — Backend Data Operations via Unit of Work (Priority: P4)

**Goal**: `IGenericRepository<T>` and `IUnitOfWork` defined in Domain; `GenericRepository<T>`, updated `CustomerRepository`, and `UnitOfWork` implemented in Infrastructure; `AuthService` and `CustomerService` inject `IUnitOfWork`; all `SaveChangesAsync` calls consolidated into `UnitOfWork.CommitAsync()`; DI updated; all existing tests updated and passing.

**Independent Test**: Run `dotnet test`; all tests green. Hit `POST /api/customers` (create) and `DELETE /api/customers/{id}` (delete) — behaviour identical to pre-refactor from the caller's perspective. Confirm `SaveChangesAsync` is called exactly once per write request (observable via test assertion on mock).

### Backend Tests for User Story 4

- [x] T027 [P] [US4] Update `backend/tests/CravePlan.Application.Tests/AuthServiceTests.cs` — replace `ICustomerRepository` mock field with `IUnitOfWork` mock; setup `_unitOfWork.Customers.Returns(_customerRepository)`; adjust all `_customerRepository.Received()` assertions to verify through `_unitOfWork.Customers`; add assertion that `_unitOfWork.Received(1).CommitAsync()` is called on successful registration
- [x] T028 [P] [US4] Update `backend/tests/CravePlan.Application.Tests/CustomerServiceTests.cs` — replace `ICustomerRepository` mock field with `IUnitOfWork` mock; setup `_unitOfWork.Customers.Returns(_customerRepository)`; add assertions verifying `CommitAsync()` is called on write operations (CreateAsync, UpdateAsync, DeleteAsync)

### Implementation for User Story 4

- [x] T018 [P] [US4] Create `IGenericRepository<T>` interface in `backend/src/CravePlan.Domain/Interfaces/IGenericRepository.cs` — `where T : class`; methods: `GetByIdAsync(Guid)`, `GetAllAsync()`, `AddAsync(T)`, `UpdateAsync(T)`, `DeleteAsync(Guid)`; no `SaveChangesAsync` or `CommitAsync` — no commit responsibility in this interface
- [x] T019 [P] [US4] Create `IUnitOfWork` interface in `backend/src/CravePlan.Domain/Interfaces/IUnitOfWork.cs` — property `ICustomerRepository Customers { get; }`; method `Task CommitAsync()`
- [x] T020 [US4] Update `ICustomerRepository` in `backend/src/CravePlan.Domain/Interfaces/ICustomerRepository.cs` — extend `IGenericRepository<Customer>`; remove all method signatures now inherited from the generic interface; keep only `Task<Customer?> GetByUserIdAsync(string userId)`
- [x] T021 [US4] Create `GenericRepository<T>` in `backend/src/CravePlan.Infrastructure/Data/Repositories/GenericRepository.cs` — `where T : class`; implements `IGenericRepository<T>`; constructor injects `ApplicationDbContext`; implements all five methods using `_dbContext.Set<T>()`; **does not call `SaveChangesAsync`**; `DeleteAsync` is a no-op if entity not found
- [x] T022 [US4] Refactor `CustomerRepository` in `backend/src/CravePlan.Infrastructure/Data/Repositories/CustomerRepository.cs` — extend `GenericRepository<Customer>`; implement `ICustomerRepository`; override `GetAllAsync` to apply `OrderBy(c => c.CreatedAt)`; add `GetByUserIdAsync` via `SingleOrDefaultAsync`; **remove all `_dbContext.SaveChangesAsync()` calls** from `AddAsync`, `UpdateAsync`, `DeleteAsync` overrides
- [x] T023 [US4] Create `UnitOfWork` in `backend/src/CravePlan.Infrastructure/Data/UnitOfWork.cs` — implements `IUnitOfWork`; constructor injects `ApplicationDbContext`; lazy-initialises `CustomerRepository` on first access; `CommitAsync()` calls `await _dbContext.SaveChangesAsync()`; implements `IDisposable` forwarding to `_dbContext`
- [x] T024 [US4] Update `AuthService` in `backend/src/CravePlan.Application/Services/AuthService.cs` — replace `ICustomerRepository` constructor parameter with `IUnitOfWork`; replace `_customerRepository.AddAsync(...)` with `_unitOfWork.Customers.AddAsync(...)`; call `await _unitOfWork.CommitAsync()` after all write staging in `RegisterAsync`
- [x] T025 [US4] Update `CustomerService` in `backend/src/CravePlan.Application/Services/CustomerService.cs` — replace `ICustomerRepository` constructor parameter with `IUnitOfWork`; replace all `_customerRepository.*` calls with `_unitOfWork.Customers.*`; call `await _unitOfWork.CommitAsync()` after every write operation in `CreateAsync`, `UpdateAsync`, `DeleteAsync`
- [x] T026 [US4] Update DI registrations in `backend/src/CravePlan.Api/Program.cs` — remove `builder.Services.AddScoped<ICustomerRepository, CustomerRepository>()`; add `builder.Services.AddScoped<IUnitOfWork, UnitOfWork>()`

**Checkpoint**: All backend tests pass; `SaveChangesAsync` called once per request; customer CRUD behaviour unchanged from callers' perspective.

---

## Phase 7: Polish & Cross-Cutting Concerns

- [x] T029 Run `dotnet test` from `backend/` and confirm all tests in `CravePlan.Domain.Tests`, `CravePlan.Application.Tests`, and `CravePlan.Api.Tests` pass with zero failures and zero compiler warnings
- [ ] T030 Run quickstart.md end-to-end validation: register user → verify green toast, no `alert()`; login → verify green toast; header shows Logout after login; click Logout → green toast, header reverts to Login; confirm `GET /api/auth/me` returns `200` with valid session and `401` without

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **Foundational (Phase 2)**: Depends on T001 (axios installed) — **BLOCKS US1, US2, US3**
- **US1 (Phase 3)**: Depends on T002 + T003 complete
- **US2 (Phase 4)**: Depends on T005 (ToastContext stub), T006 (providers wired), T011–T013 tasks
- **US3 (Phase 5)**: Depends on T003 (apiClient exists); can start as soon as Phase 2 complete
- **US4 (Phase 6)**: Fully independent of frontend phases — can run in parallel with US1/US2/US3
- **Polish (Phase 7)**: Depends on all US phases complete

### User Story Dependencies

- **US1 (P1)**: Depends on T002 + T003 (Foundational)
- **US2 (P2)**: Depends on US1 (ToastContext stub from T005, providers wired in T006); adds full UI over the stub
- **US3 (P3)**: Depends on T003 only; independent of US1 and US2
- **US4 (P4)**: Independent of all frontend work — backend-only; can run as a parallel track

### Within US4

```
T018 ─┐
T019 ─┤─→ T020 → T022 ─┐
      └──→ T021 ─────────┤→ T023 → T026
                         └──→ T024 → T027
                         └──→ T025 → T028
```

### Parallel Opportunities Per Phase

**Phase 2 (Foundational)**:
- T002 (backend endpoint) and T003 (frontend axios) are fully independent

**Phase 3 (US1)**:
- T004 (AuthContext) and T005 (ToastContext) are independent
- T008 (Header SCSS) and T009 (HomePage) can be done alongside T007 (Header.tsx)
- T010 (backend test) can be done alongside all frontend US1 tasks

**Phase 4 (US2)**:
- T011 (ToastItem.tsx), T012 (ToastItem.module.scss), T013 (ToastContainer.tsx) are all independent
- T015 (RegisterPage) and T016 (LoginPage) are independent of each other

**Phase 6 (US4)**:
- T018 (IGenericRepository) and T019 (IUnitOfWork) are independent
- T027 (AuthServiceTests) and T028 (CustomerServiceTests) are independent

---

## Parallel Execution Examples

### US1 — Two-developer split

```
Developer A                              Developer B
─────────────────────────────────────    ────────────────────────────────────
After T003 complete:                     After T002 complete:
T004 AuthContext.tsx                     T010 AuthControllerTests (me endpoint)
T005 ToastContext.tsx
↓ (after T004, T005 done)
T006 App.tsx providers
T007 Header.tsx auth toggle
T008 Header.module.scss (alongside T007)
T009 HomePage.tsx (after T007)
```

### US4 — Parallel backend tracks

```
Track A (Interfaces)    Track B (Impl)         Track C (Services + Tests)
T018 IGenericRepo  →    T021 GenericRepo   →    (wait for T019)
T019 IUnitOfWork   →    T022 CustomerRepo  →    T024 AuthService
T020 ICustomerRepo →    T023 UnitOfWork    →    T025 CustomerService
                        T026 Program.cs         T027 AuthServiceTests
                                                T028 CustomerServiceTests
```

---

## Implementation Strategy

### MVP First (US1 — Auth-Aware Header Only)

1. ✅ Complete Phase 1: Setup (T001)
2. ✅ Complete Phase 2: Foundational (T002, T003)
3. ✅ Complete Phase 3: US1 (T004–T010)
4. **STOP and VALIDATE**: Header toggles Login/Logout, logout works, backend test passes
5. Deliver and demo

### Incremental Delivery

1. Setup + Foundational → axios wired, /api/auth/me live
2. US1 → Auth-aware header (MVP)
3. US2 → Toast system replaces all `alert()` calls
4. US3 → HTTP client fully migrated; no fetch wrapper remains
5. US4 → Backend atomic commits, clean repositories
6. Polish → All tests green

### Parallel Team Strategy

With two developers:
- **Developer A**: US1 → US2 → US3 (frontend track)
- **Developer B**: US4 (backend track — fully independent)

Both developers merge when polish phase runs the full test suite.

---

## Notes

- `[P]` tasks touch different files with no shared state; safe to execute in parallel
- US1 includes a ToastContext **stub** (T005) — the full animated UI is delivered in US2 (Phase 4)
- US4 (backend) has no dependency on any frontend phase — ideal for parallel delivery
- Do not call `SaveChangesAsync` in any repository method after T022 — only `UnitOfWork.CommitAsync()` owns the commit
- Run `dotnet build` after T026 to catch any DI registration or compilation errors before final test run
