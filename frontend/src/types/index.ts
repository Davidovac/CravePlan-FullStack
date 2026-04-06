export interface OwnerDto {
  id: string;
  userId: string;
  createdAt: string;
}

export interface UserDto {
  id: string;
  email: string;
  phoneNumber?: string | null;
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
  phoneNumber?: string | null;
  firstName: string;
  lastName: string;
}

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

export interface CreatePlanDto {
  name: string;
  description: string;
  maxRestaurants: number;
  maxMenusPerRestaurant: number;
  price: number;
  reservationEnabled?: boolean;
  trialDays?: number;
  isActive?: boolean;
  features?: Record<string, unknown>;
}

export interface UpdatePlanDto extends CreatePlanDto {}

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
  featuresSnapshot: Record<string, unknown>;
  featuresOverrides: Record<string, unknown>;
}

export interface AssignPlanDto {
  planId: string;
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

export interface ActiveOwnerPlanDto {
  ownerPlan: OwnerPlanDto;
  effectiveFeatures: Record<string, unknown>;
}

export type SubscriptionStatus = "Trial" | "Active";

export interface ActivePlanDto {
  id: string;
  planId: string;
  planName: string;
  status: SubscriptionStatus;
  trialEndsAt: string | null;
  startedAt: string;
  maxRestaurants: number;
  maxMenusPerRestaurant: number;
}

export interface OwnerPanelStatusDto {
  hasActivePlan: boolean;
  activePlan: ActivePlanDto | null;
}

export interface AddressDto {
  streetAndNumber: string;
  city: string;
  postalCode: string;
  formattedAddress: string;
}

export interface RestaurantAddressInputDto {
  streetAndNumber: string;
  city: string;
  postalCode: string;
}

export interface CoordinatesDto {
  latitude: number;
  longitude: number;
}

export interface RestaurantSummaryDto {
  id: string;
  ownerId: string;
  name: string;
  thumbnail: string | null;
  averageRating: number;
  ratingCount: number;
  city: string;
  isPublished: boolean;
  isSuspended: boolean;
  createdAt: string;
  reservationEnabled: boolean;
}

export interface WorkScheduleEntryDto {
  id: string;
  dayOfWeek: number;
  dayName: string;
  isDayOff: boolean;
  openTime: string | null;
  closeTime: string | null;
}

export interface WorkScheduleDto {
  id: string;
  restaurantId: string;
  announcement: string | null;
  entries: WorkScheduleEntryDto[];
}

export interface RestaurantDetailDto {
  id: string;
  ownerId: string;
  name: string;
  phoneNumber: string;
  description: string;
  website: string | null;
  email: string | null;
  images: string[];
  thumbnail: string | null;
  averageRating: number;
  ratingCount: number;
  address: AddressDto;
  coordinates: CoordinatesDto | null;
  isPublished: boolean;
  isSuspended: boolean;
  reservationEnabled: boolean;
  createdAt: string;
  tags: RestaurantTagDto[];
  workSchedule: WorkScheduleDto | null;
}

export interface RestaurantTagDto {
  tagId: string | null;
  tagName: string | null;
  tagTypeId: string;
  tagTypeName: string;
  customValue: string | null;
}

export interface UpdateCustomTagDto {
  tagTypeId: string;
  value: string;
}

export interface CreateRestaurantDto {
  name: string;
  phoneNumber: string;
  description: string;
  website?: string | null;
  email?: string | null;
  images?: string[];
  thumbnail?: string | null;
  reservationEnabled?: boolean;
  address: RestaurantAddressInputDto;
  coordinates?: CoordinatesDto | null;
}

export interface UpdateRestaurantDto extends CreateRestaurantDto {
  tagIds: string[];
  customTags: UpdateCustomTagDto[];
}

export type TablePlacement = "Indoor" | "Bar" | "Terrace" | "Patio" | "Rooftop" | "Outdoor" | "PrivateRoom" | "Lounge";

export interface TableDto {
  id: string;
  restaurantId: string;
  maxGuests: number;
  minGuests: number | null;
  placedAt: number;
  smokingArea: boolean;
  code: string;
  reservableFrom: string | null;
  reservableTo: string | null;
}

export interface TableBatch {
  placement: number;
  tableIds: string[];
  tableCount: number;
  maxGuests: number;
  minGuests: number | null;
  smokingArea: boolean;
  reservableFrom: string | null;
  reservableTo: string | null;
  isRegularTimes: boolean;
}

export interface SaveTableBatchRequest {
  batchIds: string[] | null;
  tableCount: number;
  placedAt: number;
  maxGuests: number;
  minGuests: number | null;
  smokingArea: boolean;
  isRegularTimes: boolean;
  reservableFrom: string | null;
  reservableTo: string | null;
}

export interface CreateTableDto {
  maxGuests: number;
  minGuests?: number | null;
  placedAt: number;
  smokingArea?: boolean;
  reservableFrom?: string | null;
  reservableTo?: string | null;
}

export interface UpdateTableDto extends CreateTableDto {}

export interface AllergenDto {
  name: string;
  ingredient: string;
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

export interface MenuSectionDto {
  id: string;
  menuId: string;
  name: string;
  priorityNumber: number;
  items: MenuItemDto[];
}

export interface MenuDto {
  id: string;
  restaurantId: string;
  name: string;
  photosPriority: boolean;
  sections: MenuSectionDto[];
}

export interface CreateMenuDto {
  name: string;
}

export interface CreateMenuSectionDto {
  name: string;
}

export interface DishImageDto {
  id: string;
  url: string;
  fileName: string;
  uploadedAt: string;
}

export interface DishImageAssignmentDto {
  id: string;
  menuId: string;
  menuItemId: string;
  menuItemName: string;
  dishImage: DishImageDto;
  order: number;
}

export interface UpdateMenuDto {
  name?: string | null;
  photosPriority?: boolean | null;
}

export interface UpdateMenuSectionDto {
  name: string;
}

export interface ReorderSectionsDto {
  sectionIds: string[];
}

export interface SaveMenuItemRowDto {
  id?: string | null;
  name: string;
  price: number;
}

export interface SaveMenuItemsDto {
  items: SaveMenuItemRowDto[];
}

export interface CreateMenuItemDto {
  name: string;
  description?: string | null;
  price: number;
  isAvailable?: boolean;
  images?: string[];
  dietaryFlags?: string[];
  allergens?: AllergenDto[];
  sku?: string | null;
}

export interface UpdateMenuItemDto extends CreateMenuItemDto {}

export interface UpdateScheduleEntryDto {
  isDayOff: boolean;
  openTime?: string | null;
  closeTime?: string | null;
}

export interface UpdateScheduleEntryRequest {
  entryId: string;
  isDayOff: boolean;
  openTime: string | null;
  closeTime: string | null;
}

export interface UpdateWorkScheduleDto {
  announcement: string | null;
  entries: UpdateScheduleEntryRequest[];
}

export interface TagTypeDto {
  id: string;
  name: string;
}

export interface CreateTagTypeDto {
  name: string;
}

export interface TagDto {
  id: string;
  tagTypeId: string;
  tagTypeName?: string;
  name: string;
  slug: string;
  icon: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CreateTagDto {
  tagTypeId: string;
  name: string;
  slug: string;
  icon?: string | null;
  isActive?: boolean;
}

export interface UpdateTagDto extends CreateTagDto {}