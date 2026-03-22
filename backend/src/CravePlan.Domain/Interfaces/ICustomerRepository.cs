using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);

    Task<Customer?> GetByUserIdAsync(string userId);

    Task<IReadOnlyList<Customer>> GetAllAsync();

    Task<Customer> AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);

    Task DeleteAsync(Guid id);
}