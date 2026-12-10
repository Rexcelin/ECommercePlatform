namespace ECommercePlatform.Api.Features.Orders;

public sealed record OrderItemResponseDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public sealed record OrderResponseDto(
    int OrderId,
    int UserId,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CancelledAtUtc,
    IReadOnlyList<OrderItemResponseDto> Items,
    decimal TotalAmount);
