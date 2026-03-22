# Component Contracts: CravePlan — User Roles, Customer Entity & Auth Pages

**Branch**: `004-user-roles-auth` | **Date**: 2026-03-22

---

## LoginPage

**Route**: `/login`  
**File**: `frontend/src/pages/Login/LoginPage.tsx`  
**SCSS Module**: `frontend/src/pages/Login/LoginPage.module.scss`

### Purpose
Allows existing users to authenticate. Provides a link to the registration page for new visitors.

### Form Fields

| Field | Type | Validation |
|---|---|---|
| Email address | `<input type="email">` | Required; basic HTML5 email format |
| Password | `<input type="password">` | Required |

### Interactions

| Trigger | Behaviour |
|---|---|
| Form submit (valid) | POST to `/api/auth/login`; on success redirect to `/` |
| Form submit (invalid credentials) | Display generic inline error: *"Invalid email or password."* |
| Form submit (empty fields) | Show field-level required messages |
| "Don't have an account?" link click | Navigate to `/register` |
| Submit button | Disabled while request is in flight |

### Visual Contract

- Page background: `$color-background`
- Form card: `$color-surface`, soft shadow (`$shadow-card`), rounded corners (`$radius-card`)
- Primary CTA button: `$color-primary` background
- Error message: styled with `$color-primary` (warning/error accent in this context)
- "Don't have an account?" link: body-level text link, low visual prominence
- Follows layered page style per Constitution Principle VI

### No Props
`LoginPage` is a page component; it accepts no props.

---

## RegisterPage

**Route**: `/register`  
**File**: `frontend/src/pages/Register/RegisterPage.tsx`  
**SCSS Module**: `frontend/src/pages/Register/RegisterPage.module.scss`

### Purpose
Allows new visitors to create a CravePlan account. Validates password confirmation inline before submission.

### Form Fields

| Field | Type | Validation |
|---|---|---|
| Email address | `<input type="email">` | Required |
| Password | `<input type="password">` | Required; ≥8 chars, shown hint |
| Confirm password | `<input type="password">` | Required; must match Password |

### Interactions

| Trigger | Behaviour |
|---|---|
| Confirm password blur / submit | If `confirmPassword !== password`: show inline error without clearing other fields |
| Form submit (valid) | POST to `/api/auth/register`; on success redirect to `/` |
| Form submit (email already used) | Show inline error: *"An account with this email already exists."* |
| Form submit (password policy failure) | Show inline error from API response |
| "Already have an account?" link click | Navigate to `/login` |
| Submit button | Disabled while request is in flight |

### Visual Contract
Identical layout and visual style to `LoginPage`. Same card-on-background composition, same design token usage, same button and link styles.

### No Props
`RegisterPage` is a page component; it accepts no props.

---

## AuthService (Frontend Service)

**File**: `frontend/src/services/authService.ts`

### Purpose
Encapsulates all HTTP calls to the auth API. Uses `fetch` with `credentials: 'include'` so the browser sends and receives the httpOnly auth cookie automatically.

### Interface

```typescript
interface RegisterPayload {
  email: string;
  password: string;
  confirmPassword: string;
}

interface LoginPayload {
  email: string;
  password: string;
}

interface AuthResponse {
  userId: string;
  email: string;
  role: string;
}

interface AuthError {
  errors: string[];
}

// Functions exported:
registerUser(payload: RegisterPayload): Promise<AuthResponse>
loginUser(payload: LoginPayload): Promise<AuthResponse>
logoutUser(): Promise<void>
```

All functions throw an `AuthError`-shaped error on non-200 responses so the calling component can show error messages.

---

## Router Update

`/register` route must be added to `frontend/src/router.tsx`:

```typescript
{
  path: "/register",
  element: <RegisterPage />,
}
```

Existing `/login` route remains unchanged (points to the completed `LoginPage`).
