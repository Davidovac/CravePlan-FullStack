# Frontend Contracts: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25

---

## axiosConfig Module Contract

**File**: `frontend/src/services/axiosConfig.ts`

This module is the **single shared Axios instance** for all frontend API calls. It replaces the inline `apiClient` currently defined in `authService.ts`.

### Exports

```typescript
// The shared Axios instance — import this in all service files
export const apiClient: AxiosInstance;

// Called once at app mount (inside AuthProvider + BrowserRouter tree)
// by the AxiosSetup utility component
export function setAxiosAuthHandlers(
  clearUser: () => void,
  navigate: (path: string) => void
): void;
```

### Behaviour Contract

| Behaviour | Detail |
|-----------|--------|
| Base URL | Read from `import.meta.env.VITE_API_BASE_URL`; falls back to `"/api"` if not set |
| Credentials | `withCredentials: true` on every request (HttpOnly cookie auto-sent) |
| Auth token | Carried by HttpOnly cookie; **no Bearer header is set manually** |
| 401 handling | Calls `clearUser()` from `AuthContext`, then calls `navigate('/login')` |
| Error normalisation | Response errors resolved to `{ errors: string[] }` shape (existing behaviour from `authService.ts`) |

### Migration Impact

All calls in `authService.ts` that reference the local `apiClient` are updated to import from `axiosConfig.ts`. New service files (ownerService.ts, restaurantService.ts, etc.) use the same import.

---

## AxiosSetup Utility Component Contract

**File**: `frontend/src/components/AxiosSetup/AxiosSetup.tsx` (or inline in `App.tsx`)

```typescript
// Effect-only component — renders null, no visible output
// Must be placed inside <AuthProvider> and <BrowserRouter>
export function AxiosSetup(): null;
```

**Behaviour**: On mount, calls `setAxiosAuthHandlers(clearUser, navigate)` once and returns null. No JSX rendered.

---

## TypeScript Types (frontend/src/types/)

### Owner

```typescript
export interface OwnerDto {
  id: string;
  userId: string;
  createdAt: string;
}
```

### Plan

```typescript
export interface PlanDto {
  id: string;
  name: string;
  description: string;
  maxRestaurants: number;
  maxMenusPerRestaurant: number;
  price: number;
  reservationEnabled: boolean;
  trialDays: number;
  isActive: boolean;
  createdAt: string;
  features: Record<string, unknown>;
}
```

### OwnerPlan

```typescript
export interface OwnerPlanDto {
  id: string;
  ownerId: string;
  planId: string;
  planName: string;
  createdAt: string;
  startedAt: string;
  expiresAt: string | null;
  trialEndsAt: string | null;
  maxRestaurants: number;
  maxMenusPerRestaurant: number;
  reservationEnabled: boolean;
  isActive: boolean;
  isCancelled: boolean;
  cancelledAt: string | null;
  autoRenew: boolean;
  effectiveFeatures: Record<string, unknown>;
}
```

### Restaurant (list item)

```typescript
export interface RestaurantSummaryDto {
  id: string;
  name: string;
  thumbnail: string | null;
  averageRating: number;
  ratingCount: number;
  tags: TagDto[];
  address: AddressDto;
  coordinates: CoordinatesDto | null;
  reservationEnabled: boolean;
}

export interface AddressDto {
  streetAndNumber: string;
  city: string;
  postalCode: string;
  formattedAddress: string;
}

export interface CoordinatesDto {
  latitude: number;
  longitude: number;
}
```

### Restaurant (full detail)

```typescript
export interface RestaurantDetailDto extends RestaurantSummaryDto {
  ownerId: string;
  phoneNumber: string;
  description: string;
  website: string | null;
  email: string | null;
  images: string[];
  isPublished: boolean;
  isSuspended: boolean;
  createdAt: string;
}
```

### Table

```typescript
export type TablePlacement =
  | 'Indoor' | 'Bar' | 'Terrace' | 'Patio'
  | 'Rooftop' | 'Outdoor' | 'PrivateRoom' | 'Lounge';

export interface TableDto {
  id: string;
  restaurantId: string;
  maxGuests: number;
  minGuests: number | null;
  placedAt: number;
  placedAtName: TablePlacement;
  smokingArea: boolean;
  code: string;
  reservableFrom: string | null;
  reservableTo: string | null;
}
```

### WorkSchedule

```typescript
export interface WorkScheduleDto {
  id: string;
  restaurantId: string;
  entries: WorkScheduleEntryDto[];
}

export interface WorkScheduleEntryDto {
  id: string;
  dayOfWeek: number;   // 0=Sunday…6=Saturday
  dayName: string;
  isDayOff: boolean;
  openTime: string | null;   // "HH:mm" format
  closeTime: string | null;
}
```

### Menu / Section / Item

```typescript
export interface MenuDto {
  id: string;
  restaurantId: string;
  name: string;
  sections: MenuSectionDto[];
}

export interface MenuSectionDto {
  id: string;
  menuId: string;
  name: string;
  items: MenuItemDto[];
}

export interface MenuItemDto {
  id: string;
  menuSectionId: string;
  name: string;
  description: string | null;
  price: number;
  isAvailable: boolean;
  images: string[];
  dietaryFlags: string[];
  allergens: AllergenDto[];
  sku: string | null;
}

export interface AllergenDto {
  name: string;
  ingredient: string;
}
```

### Tag / TagType

```typescript
export interface TagDto {
  id: string;
  tagTypeId: string;
  tagTypeName: string;
  name: string;
  slug: string;
  icon: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface TagTypeDto {
  id: string;
  name: string;
}
```

---

## Service File Contracts

New service files to be created under `frontend/src/services/`:

| File | Responsibility |
|------|---------------|
| `ownerService.ts` | Owner CRUD (`/api/owners`) |
| `planService.ts` | Plan CRUD (`/api/plans`) |
| `ownerPlanService.ts` | OwnerPlan management (`/api/owners/{id}/plans`) |
| `restaurantService.ts` | Restaurant CRUD + publish/suspend actions |
| `scheduleService.ts` | WorkSchedule read + entry update |
| `tableService.ts` | Table CRUD within a restaurant |
| `menuService.ts` | Menu / Section / MenuItem CRUD |
| `tagService.ts` | Tag + TagType CRUD and restaurant-tag association |

**All service files MUST import `apiClient` from `./axiosConfig`** — not create their own Axios instances.

### Example pattern (ownerService.ts):
```typescript
import { apiClient } from './axiosConfig';
import type { OwnerDto } from '@/types';

export async function getOwners(): Promise<OwnerDto[]> {
  const response = await apiClient.get<OwnerDto[]>('/owners');
  return response.data;
}
```
