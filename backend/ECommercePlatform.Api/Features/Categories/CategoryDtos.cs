using System.ComponentModel.DataAnnotations;
using ECommercePlatform.Api.Features.Shared;

namespace ECommercePlatform.Api.Features.Categories;

public sealed class CategoryRequestDto
{
    [Required]
    [NotWhiteSpace]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record CategoryResponseDto(
    int CategoryId,
    string CategoryName,
    string? Description,
    bool IsActive);
