using ECommercePlatform.Api.Features.Carts;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Orders;

public sealed class OrderService : IOrderService
{
    private const decimal MaximumOrderTotal = 9999999999999999.99m;
    private readonly IOrderRepository _orders;

    public OrderService(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<OrderResult<OrderResponseDto>> CheckoutAsync(int userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Invalid);
        }

        await using var transaction = await _orders.BeginTransactionAsync(cancellationToken);
        try
        {
            var cart = await _orders.GetCartForCheckoutAsync(userId, cancellationToken);
            if (cart is null || cart.Items.Count == 0)
            {
                return OrderResult<OrderResponseDto>.Failure(OrderError.CartEmpty);
            }

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Placed,
                CreatedAtUtc = DateTime.UtcNow
            };

            foreach (var cartItem in cart.Items)
            {
                if (!cartItem.Product.IsActive)
                {
                    return OrderResult<OrderResponseDto>.Failure(OrderError.ProductUnavailable);
                }

                if (cartItem.Quantity <= 0 || !await _orders.TryDecrementStockAsync(
                    cartItem.ProductId,
                    cartItem.Quantity,
                    cancellationToken))
                {
                    return OrderResult<OrderResponseDto>.Failure(OrderError.InsufficientStock);
                }

                var lineTotal = cartItem.Product.Price * cartItem.Quantity;
                if (lineTotal <= 0 || order.TotalAmount > MaximumOrderTotal - lineTotal)
                {
                    return OrderResult<OrderResponseDto>.Failure(OrderError.TotalLimitExceeded);
                }

                order.TotalAmount += lineTotal;
                order.Items.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    ProductNameAtPurchase = cartItem.Product.ProductName,
                    Quantity = cartItem.Quantity,
                    UnitPriceAtPurchase = cartItem.Product.Price
                });
            }

            await _orders.AddOrderAsync(order, cancellationToken);
            await _orders.ClearCartItemsAsync(cart.CartId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return OrderResult<OrderResponseDto>.Success(ToResponse(order));
        }
        catch (DbUpdateException)
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Persistence);
        }
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(int userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Array.Empty<OrderResponseDto>();
        }

        var orders = await _orders.GetByUserIdAsync(userId, cancellationToken);
        return orders.Select(ToResponse).ToArray();
    }

    public async Task<OrderResult<OrderResponseDto>> GetMyOrderAsync(int userId, int orderId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0 || orderId <= 0)
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Invalid);
        }

        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        return order is null || order.UserId != userId
            ? OrderResult<OrderResponseDto>.Failure(OrderError.NotFound)
            : OrderResult<OrderResponseDto>.Success(ToResponse(order));
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _orders.GetAllAsync(cancellationToken);
        return orders.Select(ToResponse).ToArray();
    }

    public async Task<OrderResult<OrderResponseDto>> GetAdminOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        if (orderId <= 0)
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Invalid);
        }

        var order = await _orders.GetByIdAsync(orderId, cancellationToken);
        return order is null
            ? OrderResult<OrderResponseDto>.Failure(OrderError.NotFound)
            : OrderResult<OrderResponseDto>.Success(ToResponse(order));
    }

    public async Task<OrderResult<OrderResponseDto>> CancelOrderAsync(
        int orderId,
        int callerUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        if (orderId <= 0 || (!isAdmin && callerUserId <= 0))
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Invalid);
        }

        await using var transaction = await _orders.BeginTransactionAsync(cancellationToken);
        try
        {
            var order = await _orders.GetTrackedByIdAsync(orderId, cancellationToken);
            if (order is null || (!isAdmin && order.UserId != callerUserId))
            {
                return OrderResult<OrderResponseDto>.Failure(OrderError.NotFound);
            }

            if (order.Status != OrderStatus.Placed)
            {
                return OrderResult<OrderResponseDto>.Failure(OrderError.Conflict);
            }

            foreach (var item in order.Items)
            {
                if (!await _orders.TryRestockAsync(item.ProductId, item.Quantity, cancellationToken))
                {
                    return OrderResult<OrderResponseDto>.Failure(OrderError.Persistence);
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.CancelledAtUtc = DateTime.UtcNow;
            await _orders.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return OrderResult<OrderResponseDto>.Success(ToResponse(order));
        }
        catch (DbUpdateException)
        {
            return OrderResult<OrderResponseDto>.Failure(OrderError.Persistence);
        }
    }

    private static OrderResponseDto ToResponse(Order order)
    {
        var items = order.Items
            .OrderBy(item => item.ProductNameAtPurchase)
            .Select(item => new OrderItemResponseDto(
                item.ProductId,
                item.ProductNameAtPurchase,
                item.Quantity,
                item.UnitPriceAtPurchase,
                item.UnitPriceAtPurchase * item.Quantity))
            .ToArray();

        return new OrderResponseDto(
            order.OrderId,
            order.UserId,
            order.Status.ToString(),
            order.CreatedAtUtc,
            order.CancelledAtUtc,
            items,
            order.TotalAmount);
    }
}
