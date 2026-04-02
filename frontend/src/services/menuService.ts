import { apiClient } from "@/services/axiosConfig";
import type {
  CreateMenuDto,
  CreateMenuSectionDto,
  DishImageAssignmentDto,
  MenuDto,
  MenuItemDto,
  MenuSectionDto,
  ReorderSectionsDto,
  SaveMenuItemsDto,
  UpdateMenuDto,
  UpdateMenuSectionDto,
} from "@/types";

export async function getMenus(restaurantId: string) {
  const response = await apiClient.get<MenuDto[]>(`/restaurants/${restaurantId}/menus`);
  return response.data;
}

export async function createMenu(restaurantId: string, dto: CreateMenuDto) {
  const response = await apiClient.post<MenuDto>(`/restaurants/${restaurantId}/menus`, dto);
  return response.data;
}

export async function deleteMenu(restaurantId: string, menuId: string) {
  await apiClient.delete(`/restaurants/${restaurantId}/menus/${menuId}`);
}

export async function createMenuSection(menuId: string, dto: CreateMenuSectionDto) {
  const response = await apiClient.post<MenuSectionDto>(`/menus/${menuId}/sections`, dto);
  return response.data;
}

export async function postMenuSection(menuId: string, dto: CreateMenuSectionDto) {
  return createMenuSection(menuId, dto);
}

export async function deleteMenuSection(menuId: string, sectionId: string) {
  void menuId;
  await apiClient.delete(`/menu-sections/${sectionId}`);
}

export async function patchMenu(menuId: string, dto: UpdateMenuDto) {
  const response = await apiClient.patch<MenuDto>(`/menus/${menuId}`, dto);
  return response.data;
}

export async function patchMenuSection(sectionId: string, dto: UpdateMenuSectionDto) {
  const response = await apiClient.patch<MenuSectionDto>(`/menu-sections/${sectionId}`, dto);
  return response.data;
}

export async function reorderMenuSections(menuId: string, dto: ReorderSectionsDto) {
  const response = await apiClient.put<MenuSectionDto[]>(`/menus/${menuId}/sections/reorder`, dto);
  return response.data;
}

export async function saveMenuItems(sectionId: string, dto: SaveMenuItemsDto) {
  const response = await apiClient.put<MenuItemDto[]>(`/menu-sections/${sectionId}/items`, dto);
  return response.data;
}

export async function uploadDishImage(menuId: string, menuItemId: string, file: File) {
  const formData = new FormData();
  formData.append("file", file);

  const response = await apiClient.post<DishImageAssignmentDto>(`/menus/${menuId}/items/${menuItemId}/images`, formData, {
    headers: {
      "Content-Type": "multipart/form-data",
    },
  });

  return response.data;
}

export async function getMenuDishImages(menuId: string) {
  const response = await apiClient.get<DishImageAssignmentDto[]>(`/menus/${menuId}/dish-images`);
  return response.data;
}

export async function deleteDishImageAssignment(menuId: string, assignmentId: string) {
  await apiClient.delete(`/menus/${menuId}/dish-images/${assignmentId}`);
}