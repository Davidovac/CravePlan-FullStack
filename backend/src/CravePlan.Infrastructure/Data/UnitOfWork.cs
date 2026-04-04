using CravePlan.Domain.Interfaces;
using CravePlan.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private ICustomerRepository? _customers;
    private IDishImageAssignmentRepository? _dishImageAssignments;
    private IDishImageRepository? _dishImages;
    private IMenuRepository? _menus;
    private IOwnerRepository? _owners;
    private IRestaurantRepository? _restaurants;
    private IPlanRepository? _plans;
    private IOwnerPlanRepository? _ownerPlans;
    private ITableRepository? _tables;
    private ITagRepository? _tags;
    private ITagTypeRepository? _tagTypes;
    private IWorkScheduleRepository? _workSchedules;

    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_dbContext);

    public IDishImageAssignmentRepository DishImageAssignments => _dishImageAssignments ??= new DishImageAssignmentRepository(_dbContext);

    public IDishImageRepository DishImages => _dishImages ??= new DishImageRepository(_dbContext);

    public IOwnerRepository Owners => _owners ??= new OwnerRepository(_dbContext);

    public IPlanRepository Plans => _plans ??= new PlanRepository(_dbContext);

    public IOwnerPlanRepository OwnerPlans => _ownerPlans ??= new OwnerPlanRepository(_dbContext);

    public IRestaurantRepository Restaurants => _restaurants ??= new RestaurantRepository(_dbContext);

    public ITableRepository Tables => _tables ??= new TableRepository(_dbContext);

    public IMenuRepository Menus => _menus ??= new MenuRepository(_dbContext);

    public ITagRepository Tags => _tags ??= new TagRepository(_dbContext);

    public ITagTypeRepository TagTypes => _tagTypes ??= new TagTypeRepository(_dbContext);

    public IWorkScheduleRepository WorkSchedules => _workSchedules ??= new WorkScheduleRepository(_dbContext);

    public async Task CommitAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}