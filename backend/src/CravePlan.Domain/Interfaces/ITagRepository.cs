using CravePlan.Domain.Entities;

namespace CravePlan.Domain.Interfaces;

public interface ITagRepository : IGenericRepository<Tag>
{
    Task<Tag?> GetBySlugAsync(string slug);
}