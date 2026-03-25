using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class TagTypeRepository : GenericRepository<TagType>, ITagTypeRepository
{
    public TagTypeRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }
}