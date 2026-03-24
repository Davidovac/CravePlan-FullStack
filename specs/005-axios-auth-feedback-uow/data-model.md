# Data Model: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow`  
**Date**: 2026-03-23

---

## Overview

This feature introduces no new persistent domain entities. The changes are structural:

- **Backend**: two new Domain interfaces (`IGenericRepository<T>`, `IUnitOfWork`) and their Infrastructure implementations refactor how existing data is accessed and committed.
- **Frontend**: two in-memory transient models (`AuthSession`, `Notification`) that exist only in React context state for the duration of the browser session.

---

## Frontend Models

### AuthSession

Represents the currently authenticated user as known to the frontend. Derived from the `/api/auth/me` response on app load. Lives in `AuthContext` state; reset to `null` on logout or 401.

| Field | Type | Description |
|---|---|---|
| `userId` | `string` | Identity user ID (GUID string) |
| `email` | `string` | Authenticated user's email address |
| `role` | `string` | User role (`"Customer"` or `"Administrator"`) |

**Null state**: when `user` is `null` the session is unauthenticated. The initial `isLoading: true` state prevents components from acting on `null` before the server check completes.

**Context shape**:

```ts
interface AuthState {
  user: AuthSession | null;
  isLoading: boolean;
}

interface AuthContextValue extends AuthState {
  setUser: (user: AuthSession | null) => void;
  clearUser: () => void;
}
```

**State transitions**:

```
App mounts
  → isLoading: true, user: null
  → GET /api/auth/me
    → 200: isLoading: false, user: { userId, email, role }
    → 401: isLoading: false, user: null

Login / Register success
  → setUser({ userId, email, role })

Logout
  → POST /api/auth/logout
  → clearUser() → user: null
```

---

### Notification (Toast)

An ephemeral feedback message rendered by `ToastContainer`. Lives in `ToastContext` state only; never persisted.

| Field | Type | Description |
|---|---|---|
| `id` | `string` | Unique identifier (e.g. `crypto.randomUUID()`) used as React key |
| `type` | `'success' \| 'error'` | Controls accent colour and icon |
| `message` | `string` | Human-readable feedback text |

**Context shape**:

```ts
interface Toast {
  id: string;
  type: 'success' | 'error';
  message: string;
}

interface ToastContextValue {
  addToast: (type: Toast['type'], message: string) => void;
}
```

**Lifecycle**:
```
addToast called
  → toast appended to queue (max 5; oldest removed if exceeded)
  → setTimeout(5 000ms): toast auto-removed from queue
  → ToastItem renders with slideIn animation
  → on removal: fadeOut animation triggers before DOM removal
```

---

## Backend Interfaces (Domain Layer)

### IGenericRepository\<T\>

Defined in `CravePlan.Domain/Interfaces/IGenericRepository.cs`.

Provides standard CRUD operations for any domain entity type `T`. **No commit/save method** — staging changes in the EF Core change tracker is the only side-effect.

| Method | Signature | Description |
|---|---|---|
| `GetByIdAsync` | `Task<T?> GetByIdAsync(Guid id)` | Returns entity by primary key or `null` |
| `GetAllAsync` | `Task<IReadOnlyList<T>> GetAllAsync()` | Returns all entities |
| `AddAsync` | `Task<T> AddAsync(T entity)` | Stages the entity for insertion; returns it |
| `UpdateAsync` | `Task UpdateAsync(T entity)` | Stages the entity for update |
| `DeleteAsync` | `Task DeleteAsync(Guid id)` | Stages the entity for deletion |

**Constraint**: `T` is constrained to reference types (`where T : class`).

---

### ICustomerRepository

Defined in `CravePlan.Domain/Interfaces/ICustomerRepository.cs`.

Extends `IGenericRepository<Customer>` and adds one entity-specific query method.

| Method | Signature | Description |
|---|---|---|
| `GetByUserIdAsync` | `Task<Customer?> GetByUserIdAsync(string userId)` | Returns customer by ASP.NET Identity user ID |

All `IGenericRepository<Customer>` methods are inherited.

---

### IUnitOfWork

Defined in `CravePlan.Domain/Interfaces/IUnitOfWork.cs`.

| Member | Type | Description |
|---|---|---|
| `Customers` | `ICustomerRepository` | Access to Customer repository |
| `CommitAsync` | `Task CommitAsync()` | Flushes all staged changes to the database in a single `SaveChangesAsync` call |

All write operations in Application services MUST call `CommitAsync()` after staging changes via repository methods. Read-only operations do not need to call `CommitAsync()`.

---

## Backend Implementations (Infrastructure Layer)

### GenericRepository\<T\>

Defined in `CravePlan.Infrastructure/Data/Repositories/GenericRepository.cs`.

Implements `IGenericRepository<T>` using `ApplicationDbContext`. Accesses entities via `_dbContext.Set<T>()`. **Does not call `SaveChangesAsync`.**

| Method | Implementation approach |
|---|---|
| `GetByIdAsync` | `Set<T>().FindAsync(id)` |
| `GetAllAsync` | `Set<T>().ToListAsync()` (ordered by natural EF default) |
| `AddAsync` | `Set<T>().Add(entity)` — entity tracked as Added |
| `UpdateAsync` | `Set<T>().Update(entity)` — entity tracked as Modified |
| `DeleteAsync` | `FindAsync` then `Remove` — entity tracked as Deleted; no-op if not found |

---

### CustomerRepository

Defined in `CravePlan.Infrastructure/Data/Repositories/CustomerRepository.cs`.

Extends `GenericRepository<Customer>` and implements `ICustomerRepository`.  
Overrides `GetAllAsync` to apply ordering by `CreatedAt` (existing behaviour preserved).  
Adds `GetByUserIdAsync` via `SingleOrDefaultAsync`.  
**Removes all `SaveChangesAsync` calls** previously in `AddAsync`, `UpdateAsync`, and `DeleteAsync` overrides — these are now inherited from the generic base.

---

### UnitOfWork

Defined in `CravePlan.Infrastructure/Data/UnitOfWork.cs`.

| Member | Implementation |
|---|---|
| `Customers` | Lazy-initialised `CustomerRepository` sharing the injected `ApplicationDbContext` |
| `CommitAsync()` | `await _dbContext.SaveChangesAsync()` |

Implements `IDisposable` to forward disposal to `ApplicationDbContext` when needed. Registered as `Scoped` in DI so the same `DbContext` instance is shared within a request.

---

## Validation Rules (unchanged from existing)

| Entity | Rule |
|---|---|
| `Customer.UserId` | Non-null, non-whitespace (enforced in constructor via `ArgumentException.ThrowIfNullOrWhiteSpace`) |

No new validation rules are introduced. The `Customer` entity model is unchanged.

---

## State Transition Summary

### Backend write pipeline (new flow)

```
Service Method
  ├── _unitOfWork.Customers.AddAsync(entity)    ← stages change, no DB write
  ├── _unitOfWork.Customers.UpdateAsync(entity)  ← stages change, no DB write
  ├── ... additional stages if needed ...
  └── await _unitOfWork.CommitAsync()            ← single DB write (all or nothing)
```

### Frontend auth lifecycle

```
App.tsx mounts
  AuthProvider mounts → GET /api/auth/me
    → 200 → AuthContext: { user, isLoading: false }
    → 401 → AuthContext: { user: null, isLoading: false }

LoginPage submit success
  → POST /api/auth/login → 200
  → setUser(response)
  → addToast('success', 'Welcome back...')
  → navigate('/')

RegisterPage submit success
  → POST /api/auth/register → 200
  → setUser(response)
  → addToast('success', 'Account created...')
  → navigate('/login')

Header logout click
  → POST /api/auth/logout → 200
  → clearUser()
  → addToast('success', 'You have been signed out.')

Any auth action failure
  → addToast('error', errors[0] ?? 'Something went wrong.')
```
