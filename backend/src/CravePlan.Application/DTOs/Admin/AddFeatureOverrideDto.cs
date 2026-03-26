using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CravePlan.Application.DTOs.Admin;

public sealed class AddFeatureOverrideDto
{
    [Required]
    public string Key { get; init; } = string.Empty;

    [Required]
    public JsonElement Value { get; init; }
}