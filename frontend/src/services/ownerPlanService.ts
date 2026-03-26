import { apiClient } from "@/services/axiosConfig";
import type { OwnerPlanDto } from "@/types";

export async function getOwnerPlans(ownerId: string) {
  const response = await apiClient.get<OwnerPlanDto[]>(`/owners/${ownerId}/plans`);
  return response.data;
}

export async function getActivePlan(ownerId: string) {
  const response = await apiClient.get<OwnerPlanDto>(`/owners/${ownerId}/plans/active`);
  return response.data;
}

export async function assignPlan(ownerId: string, planId: string) {
  const response = await apiClient.post<OwnerPlanDto>(`/owners/${ownerId}/plans`, { planId });
  return response.data;
}

export async function cancelPlan(ownerId: string, planId: string) {
  await apiClient.put(`/owners/${ownerId}/plans/${planId}/cancel`);
}

export async function getEffectiveFeatures(ownerPlanId: string) {
  const response = await apiClient.get<Record<string, unknown>>(`/owner-plans/${ownerPlanId}/features`);
  return response.data;
}