namespace ECommercePlatform.Api.Features.Orders;

public interface IOrderService
{
    Task<OrderResult<OrderResponseDto>> CheckoutAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(int userId, CancellationToken cancellationToken = default);

    Task<OrderResult<OrderResponseDto>> GetMyOrderAsync(int userId, int orderId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

    Task<OrderResult<OrderResponseDto>> GetAdminOrderAsync(int orderId, CancellationToken cancellationToken = default);

    Task<OrderResult<OrderResponseDto>> CancelOrderAsync(int orderId, int callerUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
