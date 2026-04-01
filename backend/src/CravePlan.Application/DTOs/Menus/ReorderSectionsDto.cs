using System.ComponentModel.DataAnnotations;

namespace CravePlan.Application.DTOs.Menus;

public sealed class ReorderSectionsDto
{
    [Required]
    public IReadOnlyList<Guid> SectionIds { get; init; } = [];
}