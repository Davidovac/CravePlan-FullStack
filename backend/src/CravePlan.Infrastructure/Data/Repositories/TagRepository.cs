using CravePlan.Domain.Entities;
using CravePlan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class TagRepository : GenericRepository<Tag>, ITagRepository
{
    public TagRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<Tag?> GetBySlugAsync(string slug)
    {
        return await DbContext.Tags.SingleOrDefaultAsync(tag => tag.Slug == slug);
    }
}