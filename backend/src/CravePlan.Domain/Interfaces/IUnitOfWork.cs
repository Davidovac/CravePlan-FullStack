namespace CravePlan.Domain.Interfaces;

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }
    IOwnerRepository Owners { get; }
    IPlanRepository Plans { get; }
    IOwnerPlanRepository OwnerPlans { get; }
    IRestaurantRepository Restaurants { get; }
    ITableRepository Tables { get; }
    IMenuRepository Menus { get; }
    ITagRepository Tags { get; }
    ITagTypeRepository TagTypes { get; }

    Task CommitAsync();
}