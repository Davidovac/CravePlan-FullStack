using CravePlan.Domain.Interfaces;
using CravePlan.Infrastructure.Data.Repositories;

namespace CravePlan.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private ICustomerRepository? _customers;

    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_dbContext);

    public async Task CommitAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}