using System.ComponentModel.DataAnnotations;
using ECommercePlatform.Api.Features.Shared;

namespace ECommercePlatform.Api.Features.Products;

public sealed class ProductRequestDto
{
    [Required]
    [NotWhiteSpace]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record ProductResponseDto(
    int ProductId,
    string ProductName,
    string? Description,
    decimal Price,
    int CategoryId,
    bool IsActive);
