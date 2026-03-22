using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CustomerRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Customers.SingleOrDefaultAsync(customer => customer.Id == id);
    }

    public async Task<Customer?> GetByUserIdAsync(string userId)
    {
        return await _dbContext.Customers.SingleOrDefaultAsync(customer => customer.UserId == userId);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await _dbContext.Customers.OrderBy(customer => customer.CreatedAt).ToListAsync();
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync();
        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        _dbContext.Customers.Update(customer);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _dbContext.Customers.SingleOrDefaultAsync(existingCustomer => existingCustomer.Id == id);
        if (customer is null)
        {
            return;
        }

        _dbContext.Customers.Remove(customer);
        await _dbContext.SaveChangesAsync();
    }
}