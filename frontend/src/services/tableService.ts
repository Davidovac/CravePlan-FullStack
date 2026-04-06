import { apiClient } from "@/services/axiosConfig";
import type { SaveTableBatchRequest, TableDto } from "@/types";

const buildTablesUrl = (restaurantId: string) => `/restaurants/${restaurantId}/tables`;

export async function getTables(restaurantId: string) {
  const response = await apiClient.get<TableDto[]>(buildTablesUrl(restaurantId));
  return response.data;
}

export async function saveTables(restaurantId: string, dto: SaveTableBatchRequest) {
  const response = await apiClient.put<TableDto[]>(buildTablesUrl(restaurantId), dto);
  return response.data;
}