using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetByUserIdAsync(string userId);
}