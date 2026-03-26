using AutoMapper;
using CravePlan.Application.Common;
using CravePlan.Application.DTOs.Owners;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class OwnerService : IOwnerService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public OwnerService(IUnitOfWork unitOfWork, IUserService userService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OwnerDto>> GetAllAsync()
    {
        var owners = await _unitOfWork.Owners.GetAllAsync();
        return owners.Select(_mapper.Map<OwnerDto>).ToArray();
    }

    public async Task<OwnerDto?> GetByIdAsync(Guid id)
    {
        var owner = await _unitOfWork.Owners.GetByIdAsync(id);
        return owner is null ? null : _mapper.Map<OwnerDto>(owner);
    }

    public async Task<OwnerDto?> GetByUserIdAsync(string userId)
    {
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId);
        return owner is null ? null : _mapper.Map<OwnerDto>(owner);
    }

    public async Task<OwnerDto> CreateAsync(string userId)
    {
        if (!await _userService.UserExistsAsync(userId))
        {
            throw new NotFoundException($"User '{userId}' was not found.");
        }

        var existingOwner = await _unitOfWork.Owners.GetByUserIdAsync(userId);
        if (existingOwner is not null)
        {
            throw new ConflictException($"Owner for user '{userId}' already exists.");
        }

        var createdOwner = await _unitOfWork.Owners.AddAsync(new Owner(userId));
        await _userService.AssignRoleAsync(userId, RoleNames.Owner);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<OwnerDto>(createdOwner);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingOwner = await _unitOfWork.Owners.GetByIdAsync(id);
        if (existingOwner is null)
        {
            return false;
        }

        await _unitOfWork.Owners.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return true;
    }
}