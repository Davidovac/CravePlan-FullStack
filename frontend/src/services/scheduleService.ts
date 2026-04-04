import { apiClient } from "@/services/axiosConfig";
import type { UpdateWorkScheduleDto, WorkScheduleDto } from "@/types";

export async function getSchedule(restaurantId: string) {
  const response = await apiClient.get<WorkScheduleDto>(`/restaurants/${restaurantId}/schedule`);
  return response.data;
}

export async function updateSchedule(restaurantId: string, dto: UpdateWorkScheduleDto) {
  const response = await apiClient.put<WorkScheduleDto>(`/restaurants/${restaurantId}/schedule`, dto);
  return response.data;
}