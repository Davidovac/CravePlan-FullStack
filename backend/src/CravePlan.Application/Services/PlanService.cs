using AutoMapper;
using CravePlan.Application.DTOs.Plans;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class PlanService : IPlanService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PlanDto>> GetAllAsync()
    {
        var plans = await _unitOfWork.Plans.GetAllAsync();
        return plans.Select(_mapper.Map<PlanDto>).ToArray();
    }

    public async Task<IReadOnlyList<PlanDto>> GetAllActiveAsync()
    {
        var plans = await _unitOfWork.Plans.GetAllActiveAsync();
        return plans.Select(_mapper.Map<PlanDto>).ToArray();
    }

    public async Task<PlanDto?> GetByIdAsync(Guid id)
    {
        var plan = await _unitOfWork.Plans.GetByIdAsync(id);
        return plan is null ? null : _mapper.Map<PlanDto>(plan);
    }

    public async Task<PlanDto> CreateAsync(CreatePlanDto dto)
    {
        var createdPlan = await _unitOfWork.Plans.AddAsync(new Plan(
            dto.Name,
            dto.Description,
            dto.MaxRestaurants,
            dto.MaxMenusPerRestaurant,
            dto.Price,
            dto.ReservationEnabled,
            dto.TrialDays,
            dto.IsActive,
            dto.Features));

        await _unitOfWork.CommitAsync();
        return _mapper.Map<PlanDto>(createdPlan);
    }

    public async Task<PlanDto?> UpdateAsync(Guid id, UpdatePlanDto dto)
    {
        var existingPlan = await _unitOfWork.Plans.GetByIdAsync(id);
        if (existingPlan is null)
        {
            return null;
        }

        existingPlan.Update(
            dto.Name,
            dto.Description,
            dto.MaxRestaurants,
            dto.MaxMenusPerRestaurant,
            dto.Price,
            dto.ReservationEnabled,
            dto.TrialDays,
            dto.IsActive,
            dto.Features);

        await _unitOfWork.Plans.UpdateAsync(existingPlan);
        await _unitOfWork.CommitAsync();
        return _mapper.Map<PlanDto>(existingPlan);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingPlan = await _unitOfWork.Plans.GetByIdAsync(id);
        if (existingPlan is null)
        {
            return false;
        }

        await _unitOfWork.Plans.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return true;
    }
}