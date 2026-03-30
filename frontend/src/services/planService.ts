import { apiClient } from "@/services/axiosConfig";
import type { CreatePlanDto, PlanDto, UpdatePlanDto } from "@/types";

export async function getPlans() {
  const response = await apiClient.get<PlanDto[]>("/plans");
  return response.data;
}

export async function getActivePlans() {
  const response = await apiClient.get<PlanDto[]>("/plans/active");
  return response.data;
}

export async function getPlanById(id: string) {
  const response = await apiClient.get<PlanDto>(`/plans/${id}`);
  return response.data;
}

export async function createPlan(dto: CreatePlanDto) {
  const response = await apiClient.post<PlanDto>("/plans", dto);
  return response.data;
}

export async function updatePlan(id: string, dto: UpdatePlanDto) {
  const response = await apiClient.put<PlanDto>(`/plans/${id}`, dto);
  return response.data;
}

export async function deletePlan(id: string) {
  await apiClient.delete(`/plans/${id}`);
}