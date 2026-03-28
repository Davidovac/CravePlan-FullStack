import { apiClient } from "@/services/axiosConfig";
import type {
  AddFeatureOverrideDto,
  AdminOwnerDto,
  AssignPlanDto,
  CreateUserInviteDto,
  OwnerPlanDto,
  OwnerDto,
  UpdateUserDto,
  UserDto,
} from "@/types";

export async function getUsers(query?: string) {
  const response = await apiClient.get<UserDto[]>("/admin/users", {
    params: query ? { query } : undefined,
  });

  return response.data;
}

export async function getUserById(id: string) {
  const response = await apiClient.get<UserDto>(`/admin/users/${id}`);
  return response.data;
}

export async function createUser(dto: CreateUserInviteDto) {
  const response = await apiClient.post<UserDto>("/admin/users", dto);
  return response.data;
}

export async function updateUser(id: string, dto: UpdateUserDto) {
  const response = await apiClient.put<UserDto>(`/admin/users/${id}`, dto);
  return response.data;
}

export async function deactivateUser(id: string) {
  await apiClient.post(`/admin/users/${id}/deactivate`);
}

export async function activateUser(id: string) {
  await apiClient.post(`/admin/users/${id}/activate`);
}

export async function demoteToUser(id: string) {
  await apiClient.post(`/admin/users/${id}/demote`);
}

export async function promoteToOwner(id: string) {
  const response = await apiClient.post<OwnerDto>(`/admin/users/${id}/promote-owner`);
  return response.data;
}

export async function getOwners() {
  const response = await apiClient.get<AdminOwnerDto[]>("/admin/owners");
  return response.data;
}

export async function getOwnerById(id: string) {
  const response = await apiClient.get<AdminOwnerDto>(`/admin/owners/${id}`);
  return response.data;
}

export async function assignOwnerPlan(ownerId: string, planId: string) {
  const payload: AssignPlanDto = { planId };
  const response = await apiClient.post<OwnerPlanDto>(`/admin/owners/${ownerId}/plans`, payload);
  return response.data;
}

export async function cancelOwnerPlan(ownerId: string, ownerPlanId: string) {
  await apiClient.post(`/admin/owners/${ownerId}/plans/${ownerPlanId}/cancel`);
}

export async function addFeatureOverride(ownerId: string, ownerPlanId: string, dto: AddFeatureOverrideDto) {
  const response = await apiClient.post<OwnerPlanDto>(`/admin/owners/${ownerId}/plans/${ownerPlanId}/feature-overrides`, dto);
  return response.data;
}