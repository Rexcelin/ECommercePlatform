using ECommercePlatform.Api.Features.Shared;
using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Carts;

public sealed class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Cart?> GetForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return CartQuery(tracking: false)
            .SingleOrDefaultAsync(cart => cart.UserId == userId, cancellationToken);
    }

    public Task<Cart?> GetTrackedForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return CartQuery(tracking: true)
            .SingleOrDefaultAsync(cart => cart.UserId == userId, cancellationToken);
    }

    public async Task<Cart> GetOrCreateTrackedForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetTrackedForUserAsync(userId, cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart { UserId = userId };
        _context.Carts.Add(cart);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return cart;
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsUniqueConstraintViolation(exception))
        {
            _context.Entry(cart).State = EntityState.Detached;
            return await GetTrackedForUserAsync(userId, cancellationToken)
                ?? throw new InvalidOperationException("The cart was concurrently created but could not be reloaded.");
        }
    }

    public void AddItem(CartItem item) => _context.CartItems.Add(item);

    public void RemoveItem(CartItem item) => _context.CartItems.Remove(item);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Cart> CartQuery(bool tracking)
    {
        var query = _context.Carts
            .Include(cart => cart.Items)
            .ThenInclude(item => item.Product);

        return tracking ? query : query.AsNoTracking();
    }
}
