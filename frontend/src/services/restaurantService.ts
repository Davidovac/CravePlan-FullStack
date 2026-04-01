import { apiClient } from "@/services/axiosConfig";
import type { CreateRestaurantDto, RestaurantDetailDto, RestaurantSummaryDto, UpdateRestaurantDto } from "@/types";

export async function getRestaurants(page = 1, pageSize = 20, tagSlug?: string) {
  const response = await apiClient.get<RestaurantSummaryDto[]>("/restaurants", {
    params: { page, pageSize, tagSlug },
  });
  return response.data;
}

export async function getRestaurantById(id: string) {
  const response = await apiClient.get<RestaurantDetailDto>(`/restaurants/${id}`);
  return response.data;
}

export async function getMyRestaurants() {
  const response = await apiClient.get<RestaurantDetailDto[]>("/restaurants/mine");
  return response.data;
}

export async function createRestaurant(dto: CreateRestaurantDto) {
  const response = await apiClient.post<RestaurantDetailDto>("/restaurants", dto);
  return response.data;
}

export async function updateRestaurant(id: string, dto: UpdateRestaurantDto) {
  const response = await apiClient.put<RestaurantDetailDto>(`/restaurants/${id}`, dto);
  return response.data;
}

export async function publishRestaurant(id: string) {
  await apiClient.post(`/restaurants/${id}/publish`);
}

export async function unpublishRestaurant(id: string) {
  await apiClient.post(`/restaurants/${id}/unpublish`);
}

export async function uploadRestaurantImage(id: string, file: File) {
  const formData = new FormData();
  formData.append("file", file);

  const response = await apiClient.post<{ imageUrl: string }>(`/restaurants/${id}/images`, formData, {
    headers: {
      "Content-Type": "multipart/form-data",
    },
  });

  return response.data;
}

export async function deleteRestaurantImage(id: string, imageUrl: string) {
  await apiClient.delete(`/restaurants/${id}/images`, {
    data: { imageUrl },
  });
}

export async function suspendRestaurant(id: string) {
  await apiClient.post(`/restaurants/${id}/suspend`);
}

export async function deleteRestaurant(id: string) {
  await apiClient.delete(`/restaurants/${id}`);
}