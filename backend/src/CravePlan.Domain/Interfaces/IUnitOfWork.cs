namespace CravePlan.Domain.Interfaces;

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }

    Task CommitAsync();
}