using CravePlan.Application.DTOs.Plans;

namespace CravePlan.Application.Interfaces;

public interface IPlanService
{
    Task<IReadOnlyList<PlanDto>> GetAllAsync();

    Task<IReadOnlyList<PlanDto>> GetAllActiveAsync();

    Task<PlanDto?> GetByIdAsync(Guid id);

    Task<PlanDto> CreateAsync(CreatePlanDto dto);

    Task<PlanDto?> UpdateAsync(Guid id, UpdatePlanDto dto);

    Task<bool> DeleteAsync(Guid id);
}