namespace ECommercePlatform.Api.Features.Carts;

public interface ICartRepository
{
    Task<Cart?> GetForUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<Cart?> GetTrackedForUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<Cart> GetOrCreateTrackedForUserAsync(int userId, CancellationToken cancellationToken = default);

    void AddItem(CartItem item);

    void RemoveItem(CartItem item);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
