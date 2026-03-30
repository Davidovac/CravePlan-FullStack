import { apiClient } from "@/services/axiosConfig";
import type { ActivePlanDto, OwnerPanelStatusDto } from "@/types";

export async function getOwnerPanelStatus() {
  const response = await apiClient.get<OwnerPanelStatusDto>("/owner/panel");
  return response.data;
}

export async function subscribeToPlan(planId: string) {
  const response = await apiClient.post<ActivePlanDto>("/owner/panel/subscribe", { planId });
  return response.data;
}