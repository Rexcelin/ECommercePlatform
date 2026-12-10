using ECommercePlatform.Api.Features.Carts;

namespace ECommercePlatform.Api.Features.Orders;

public interface IOrderRepository
{
    Task<IOrderTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task<Cart?> GetCartForCheckoutAsync(int userId, CancellationToken cancellationToken = default);

    Task<bool> TryDecrementStockAsync(int productId, int quantity, CancellationToken cancellationToken = default);

    Task<bool> TryRestockAsync(int productId, int quantity, CancellationToken cancellationToken = default);

    Task AddOrderAsync(Order order, CancellationToken cancellationToken = default);

    Task ClearCartItemsAsync(int cartId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task<Order?> GetTrackedByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
