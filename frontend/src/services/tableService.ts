import { apiClient } from "@/services/axiosConfig";
import type { CreateTableDto, TableDto, UpdateTableDto } from "@/types";

export async function getTablesByRestaurant(restaurantId: string) {
  const response = await apiClient.get<TableDto[]>(`/restaurants/${restaurantId}/tables`);
  return response.data;
}

export async function createTable(restaurantId: string, dto: CreateTableDto) {
  const response = await apiClient.post<TableDto>(`/restaurants/${restaurantId}/tables`, dto);
  return response.data;
}

export async function updateTable(restaurantId: string, tableId: string, dto: UpdateTableDto) {
  const response = await apiClient.put<TableDto>(`/restaurants/${restaurantId}/tables/${tableId}`, dto);
  return response.data;
}

export async function deleteTable(restaurantId: string, tableId: string) {
  await apiClient.delete(`/restaurants/${restaurantId}/tables/${tableId}`);
}