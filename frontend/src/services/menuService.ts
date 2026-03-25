import { apiClient } from "@/services/axiosConfig";
import type {
  CreateMenuDto,
  CreateMenuItemDto,
  CreateMenuSectionDto,
  MenuDto,
  MenuItemDto,
  MenuSectionDto,
  UpdateMenuItemDto,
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

export async function deleteMenuSection(menuId: string, sectionId: string) {
  await apiClient.delete(`/menus/${menuId}/sections/${sectionId}`);
}

export async function createMenuItem(sectionId: string, dto: CreateMenuItemDto) {
  const response = await apiClient.post<MenuItemDto>(`/menu-sections/${sectionId}/items`, dto);
  return response.data;
}

export async function updateMenuItem(sectionId: string, itemId: string, dto: UpdateMenuItemDto) {
  const response = await apiClient.put<MenuItemDto>(`/menu-sections/${sectionId}/items/${itemId}`, dto);
  return response.data;
}

export async function deleteMenuItem(sectionId: string, itemId: string) {
  await apiClient.delete(`/menu-sections/${sectionId}/items/${itemId}`);
}