import { apiClient } from "@/services/axiosConfig";
import type { OwnerDto } from "@/types";

export async function getOwners() {
  const response = await apiClient.get<OwnerDto[]>("/owners");
  return response.data;
}

export async function getOwnerById(id: string) {
  const response = await apiClient.get<OwnerDto>(`/owners/${id}`);
  return response.data;
}

export async function createOwner(userId: string) {
  const response = await apiClient.post<OwnerDto>("/owners", { userId });
  return response.data;
}

export async function deleteOwner(id: string) {
  await apiClient.delete(`/owners/${id}`);
}