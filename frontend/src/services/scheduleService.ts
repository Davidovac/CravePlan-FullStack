import { apiClient } from "@/services/axiosConfig";
import type { UpdateScheduleEntryDto, WorkScheduleDto } from "@/types";

export async function getSchedule(restaurantId: string) {
  const response = await apiClient.get<WorkScheduleDto>(`/restaurants/${restaurantId}/schedule`);
  return response.data;
}

export async function updateScheduleEntry(restaurantId: string, entryId: string, dto: UpdateScheduleEntryDto) {
  const response = await apiClient.put(`${`/restaurants/${restaurantId}/schedule/entries/${entryId}`}`, dto);
  return response.data;
}