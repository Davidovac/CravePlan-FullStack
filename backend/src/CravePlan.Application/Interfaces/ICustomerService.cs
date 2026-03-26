using CravePlan.Application.DTOs.Customers;

namespace CravePlan.Application.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();

    Task<CustomerDto?> GetByIdAsync(Guid id);

    Task<CustomerDto?> GetByUserIdAsync(string userId);

    Task<CustomerDto> CreateAsync(string userId);

    Task<CustomerDto?> UpdateAsync(Guid id, UpdateCustomerDto dto);

    Task<bool> DeleteAsync(Guid id);
}