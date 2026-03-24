using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public CustomerService(IUnitOfWork unitOfWork, IUserService userService)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
    {
        var customers = await _unitOfWork.Customers.GetAllAsync();
        return customers.Select(Map).ToArray();
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id);
        return customer is null ? null : Map(customer);
    }

    public async Task<CustomerDto?> GetByUserIdAsync(string userId)
    {
        var customer = await _unitOfWork.Customers.GetByUserIdAsync(userId);
        return customer is null ? null : Map(customer);
    }

    public async Task<(CustomerDto? Customer, CreateCustomerError? Error)> CreateAsync(string userId)
    {
        if (!await _userService.UserExistsAsync(userId))
        {
            return (null, CreateCustomerError.UserNotFound);
        }

        var existingCustomer = await _unitOfWork.Customers.GetByUserIdAsync(userId);
        if (existingCustomer is not null)
        {
            return (null, CreateCustomerError.AlreadyExists);
        }

        var createdCustomer = await _unitOfWork.Customers.AddAsync(new Customer(userId));
        await _unitOfWork.CommitAsync();
        return (Map(createdCustomer), null);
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
        return Map(customer);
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

    private static CustomerDto Map(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            UserId = customer.UserId,
            CreatedAt = customer.CreatedAt,
        };
    }
}