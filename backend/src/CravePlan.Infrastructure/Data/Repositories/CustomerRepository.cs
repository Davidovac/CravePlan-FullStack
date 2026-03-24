using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<Customer?> GetByUserIdAsync(string userId)
    {
        return await DbContext.Customers.SingleOrDefaultAsync(customer => customer.UserId == userId);
    }

    public override async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await DbContext.Customers.OrderBy(customer => customer.CreatedAt).ToListAsync();
    }
}