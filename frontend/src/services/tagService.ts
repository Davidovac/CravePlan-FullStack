import { apiClient } from "@/services/axiosConfig";
import type { CreateTagDto, CreateTagTypeDto, TagDto, TagTypeDto, UpdateTagDto } from "@/types";

export async function getTagTypes() {
  const response = await apiClient.get<TagTypeDto[]>("/tag-types");
  return response.data;
}

export async function createTagType(dto: CreateTagTypeDto) {
  const response = await apiClient.post<TagTypeDto>("/tag-types", dto);
  return response.data;
}

export async function getTags(active?: boolean) {
  const response = await apiClient.get<TagDto[]>("/tags", { params: { active } });
  return response.data;
}

export async function getTagsByType(tagTypeId: string) {
  const response = await apiClient.get<TagDto[]>(`/tags/by-type/${tagTypeId}`);
  return response.data;
}

export async function createTag(dto: CreateTagDto) {
  const response = await apiClient.post<TagDto>("/tags", dto);
  return response.data;
}

export async function updateTag(id: string, dto: UpdateTagDto) {
  const response = await apiClient.put<TagDto>(`/tags/${id}`, dto);
  return response.data;
}

export async function addTagToRestaurant(restaurantId: string, tagId: string) {
  await apiClient.post(`/restaurants/${restaurantId}/tags/${tagId}`);
}

export async function removeTagFromRestaurant(restaurantId: string, tagId: string) {
  await apiClient.delete(`/restaurants/${restaurantId}/tags/${tagId}`);
}

export async function getRestaurantTags(restaurantId: string) {
  const response = await apiClient.get<TagDto[]>(`/restaurants/${restaurantId}/tags`);
  return response.data;
}