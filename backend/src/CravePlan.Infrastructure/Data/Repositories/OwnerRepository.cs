using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class OwnerRepository : GenericRepository<Owner>, IOwnerRepository
{
    public OwnerRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<Owner?> GetByUserIdAsync(string userId)
    {
        return await DbContext.Owners.SingleOrDefaultAsync(owner => owner.UserId == userId);
    }
}