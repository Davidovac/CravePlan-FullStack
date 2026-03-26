using AutoMapper;
using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Mapping;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Exceptions;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public CustomerService(IUnitOfWork unitOfWork, IUserService userService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        return customers.Select(_mapper.Map<CustomerDto>).ToArray();
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        return customer is null ? null : _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDto?> GetByUserIdAsync(string userId)
    {
        var customer = await _unitOfWork.Customers.GetByUserIdAsync(userId);
        return customer is null ? null : _mapper.Map<CustomerDto>(customer);
    }

    public async Task<CustomerDto> CreateAsync(string userId)
    {
        if (!await _userService.UserExistsAsync(userId))
        {
            throw new NotFoundException($"User '{userId}' was not found.");
        }

        var existingCustomer = await _unitOfWork.Customers.GetByUserIdAsync(userId);
        if (existingCustomer is not null)
        {
            throw new ConflictException($"Customer for user '{userId}' already exists.");
        }

        var createdCustomer = await _unitOfWork.Customers.AddAsync(new Customer(userId));
        await _unitOfWork.CommitAsync();
        return _mapper.Map<CustomerDto>(createdCustomer);
    }

    public async Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        if (customer is null)
        {
            return null;
        }

        await _unitOfWork.Customers.UpdateAsync(customer);
        await _unitOfWork.CommitAsync();
        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(id);
        if (existingCustomer is null)
        {
            return false;
        }

        await _unitOfWork.Customers.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return true;
    }
}