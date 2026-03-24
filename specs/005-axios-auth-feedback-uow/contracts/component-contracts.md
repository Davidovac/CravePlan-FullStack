# Component Contracts: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow`  
**Date**: 2026-03-23

---

## Context Contracts

### AuthContext

**File**: `src/contexts/AuthContext.tsx`  
**Purpose**: Single source of truth for the current user's authenticated identity. Fetches `/api/auth/me` on mount to hydrate from an existing session cookie.

**Exported shape**:

```ts
interface AuthSession {
  userId: string;
  email: string;
  role: string;
}

interface AuthContextValue {
  user: AuthSession | null;   // null = unauthenticated
  isLoading: boolean;         // true during the initial /api/auth/me check
  setUser: (user: AuthSession | null) => void;
  clearUser: () => void;      // semantically equivalent to setUser(null)
}
```

**Exported items**:
- `AuthProvider` — React component; wrap `RouterProvider` in `App.tsx`
- `useAuth()` — hook; throws if used outside `AuthProvider`

**Behaviour**:
- On mount: sets `isLoading: true`, calls `getCurrentUser()` from `authService`
- On 200 response: `user = response`, `isLoading = false`
- On 401 / network error: `user = null`, `isLoading = false`
- `setUser(u)`: used by `LoginPage` and `RegisterPage` after a successful auth action
- `clearUser()`: used by `Header` logout handler

**Usage example**:
```tsx
const { user, isLoading, clearUser } = useAuth();
```

---

### ToastContext

**File**: `src/contexts/ToastContext.tsx`  
**Purpose**: Manages the queue of active in-app notifications. Provides `addToast` to all consumers.

**Exported shape**:

```ts
interface Toast {
  id: string;           // crypto.randomUUID()
  type: 'success' | 'error';
  message: string;
}

interface ToastContextValue {
  addToast: (type: Toast['type'], message: string) => void;
}
```

**Exported items**:
- `ToastProvider` — React component; wrap alongside `AuthProvider` in `App.tsx`; renders `ToastContainer` internally
- `useToast()` — hook; throws if used outside `ToastProvider`

**Behaviour**:
- `addToast` appends to the queue; if the queue exceeds 5, the oldest toast is evicted
- Each toast auto-removes after `TOAST_DURATION_MS` (5 000ms constant)
- `ToastContainer` is rendered inside `ToastProvider` — consumers do not need to render it separately

**Usage example**:
```tsx
const { addToast } = useToast();
addToast('success', 'You have been signed out.');
addToast('error', 'Invalid email or password.');
```

---

## Component Contracts

### Header (modified)

**File**: `src/components/Header/Header.tsx`  
**Change**: `loginHref` prop removed. Auth state is read from `useAuth()` internally.

**Props (updated)**:

```ts
type HeaderProps = {
  navLinks: NavLink[];
  utilityControls: UtilityControl[];
  // loginHref REMOVED — managed internally via AuthContext
};
```

**Behaviour**:
- While `isLoading: true` → shows neither Login nor Logout (empty utility area or skeleton width placeholder); prevents FOUC
- When `user === null` → renders `<Link to="/login">Login</Link>` with `.loginLink` style
- When `user !== null` → renders `<button>Logout</button>` with `.logoutButton` style
- On Logout click:
  1. Calls `logoutUser()` from `authService`
  2. On success: calls `clearUser()`, then `addToast('success', 'You have been signed out.')`
  3. On failure: calls `addToast('error', errorMessage)`
  4. Does NOT navigate away (user stays on current page)

**SCSS**:
- `.logoutButton` — mirrors `.loginLink` visually (same size, same pill shape, same `$color-primary` background)

**Callers that must be updated**:
- `HomePage.tsx` — remove `loginHref="/login"` prop

---

### ToastContainer

**File**: `src/components/Toast/ToastContainer.tsx`  
**Purpose**: Renders the active toast queue. Rendered internally by `ToastProvider`.

**Props**: none (reads from `ToastContext` via `useToast`)

**Layout**:
- Fixed positioning: bottom-right corner, margin `1.5rem`; z-index above header (`z-index: 200`)
- Vertical stack; newest toast appended below; gap `0.5rem`

---

### ToastItem

**File**: `src/components/Toast/ToastItem.tsx`  
**Purpose**: Renders a single notification. Auto-dismisses after `TOAST_DURATION_MS`.

**Props**:

```ts
type ToastItemProps = {
  toast: Toast;
  onDismiss: (id: string) => void;
};
```

**Visual anatomy**:
- Container: `$color-surface` background, `$radius-card` (`24px`) border-radius, `$shadow-card` shadow
- Left accent border: `$color-accent` (4px) for `success`; `$color-primary` (4px) for `error`
- Icon: inline SVG checkmark (success) or ×-circle (error); `$color-accent` / `$color-primary` fill
- Message text: `$color-text`, `0.875rem`, single line (truncated if overflow)
- Close button: × character; opacity 0.5; hover opacity 1

**Animation**:
- Enter: `slideIn` keyframe — translate from `100%` to `0` on X axis over `150ms ease-out`
- Exit: `fadeOut` keyframe — `opacity: 1 → 0` over `200ms ease-in` before DOM removal

**Auto-dismiss**: `useEffect` with `setTimeout(onDismiss, TOAST_DURATION_MS)` on mount; cleanup on unmount

---

## API Client Contract

### `apiClient` (axios instance)

**File**: `src/services/authService.ts` (or extracted to `src/lib/apiClient.ts` at implementer's discretion)

**Configuration**:
```ts
const apiClient = axios.create({
  baseURL: '/api',
  withCredentials: true,
});
```

**Response interceptor** normalises errors:
```ts
// On any response error:
// 1. Attempt to parse response.data as { errors: string[] }
// 2. If not present, wrap: { errors: ['Something went wrong.'] }
// 3. Reject with the normalised AuthError object
```

**Exported functions** (from `authService.ts`):

| Function | Signature | Notes |
|---|---|---|
| `getCurrentUser` | `() => Promise<AuthSession>` | `GET /api/auth/me`; throws `AuthError` on 401 |
| `registerUser` | `(payload: RegisterPayload) => Promise<AuthSession>` | `POST /api/auth/register` |
| `loginUser` | `(payload: LoginPayload) => Promise<AuthSession>` | `POST /api/auth/login` |
| `logoutUser` | `() => Promise<void>` | `POST /api/auth/logout` |

**Type compatibility**: `AuthSession` returned by `getCurrentUser`, `registerUser`, `loginUser` matches `AuthContextValue.user`. No type bridging needed.

**Error shape** (unchanged from existing `AuthError`):
```ts
interface AuthError {
  errors: string[];
}
```
