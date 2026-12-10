using System.ComponentModel.DataAnnotations;

namespace ECommercePlatform.Api.Features.Carts;

public sealed class AddCartItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public sealed class UpdateCartItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public sealed record CartItemResponseDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    int AvailableStock,
    bool IsAvailable);

public sealed record CartResponseDto(
    int? CartId,
    IReadOnlyList<CartItemResponseDto> Items,
    decimal Total);
