using CravePlan.Application.DTOs.Customers;
using CravePlan.Application.Interfaces;
using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserService _userService;

    public CustomerService(ICustomerRepository customerRepository, IUserService userService)
    {
        _customerRepository = customerRepository;
        _userService = userService;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();
        return customers.Select(Map).ToArray();
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        return customer is null ? null : Map(customer);
    }

    public async Task<CustomerDto?> GetByUserIdAsync(string userId)
    {
        var customer = await _customerRepository.GetByUserIdAsync(userId);
        return customer is null ? null : Map(customer);
    }

    public async Task<(CustomerDto? Customer, CreateCustomerError? Error)> CreateAsync(string userId)
    {
        if (!await _userService.UserExistsAsync(userId))
        {
            return (null, CreateCustomerError.UserNotFound);
        }

        var existingCustomer = await _customerRepository.GetByUserIdAsync(userId);
        if (existingCustomer is not null)
        {
            return (null, CreateCustomerError.AlreadyExists);
        }

        var createdCustomer = await _customerRepository.AddAsync(new Customer(userId));
        return (Map(createdCustomer), null);
    }

    public async Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer is null)
        {
            return null;
        }

        await _customerRepository.UpdateAsync(customer);
        return Map(customer);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingCustomer = await _customerRepository.GetByIdAsync(id);
        if (existingCustomer is null)
        {
            return false;
        }

        await _customerRepository.DeleteAsync(id);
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