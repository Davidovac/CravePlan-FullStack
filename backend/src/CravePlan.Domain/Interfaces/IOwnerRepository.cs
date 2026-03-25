using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface IOwnerRepository : IGenericRepository<Owner>
{
    Task<Owner?> GetByUserIdAsync(string userId);
}