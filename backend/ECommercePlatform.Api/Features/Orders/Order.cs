namespace ECommercePlatform.Api.Features.Orders;

public enum OrderStatus
{
    Placed,
    Cancelled
}

public sealed class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Placed;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAtUtc { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public sealed class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public string ProductNameAtPurchase { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPriceAtPurchase { get; set; }

    public Order Order { get; set; } = null!;
}
