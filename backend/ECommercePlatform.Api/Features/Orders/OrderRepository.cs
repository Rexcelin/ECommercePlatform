using ECommercePlatform.Api.Features.Carts;
using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommercePlatform.Api.Features.Orders;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IOrderTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new EfOrderTransaction(transaction);
    }

    public Task<Cart?> GetCartForCheckoutAsync(int userId, CancellationToken cancellationToken = default)
    {
        return _context.Carts
            .AsNoTracking()
            .Include(cart => cart.Items)
            .ThenInclude(item => item.Product)
            .SingleOrDefaultAsync(cart => cart.UserId == userId, cancellationToken);
    }

    public async Task<bool> TryDecrementStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        var affected = await _context.Products
            .Where(product => product.ProductId == productId && product.IsActive && product.StockQuantity >= quantity)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                product => product.StockQuantity,
                product => product.StockQuantity - quantity), cancellationToken);

        return affected == 1;
    }

    public async Task<bool> TryRestockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
    {
        var affected = await _context.Products
            .Where(product => product.ProductId == productId && product.StockQuantity <= int.MaxValue - quantity)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                product => product.StockQuantity,
                product => product.StockQuantity + quantity), cancellationToken);

        return affected == 1;
    }

    public async Task AddOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task ClearCartItemsAsync(int cartId, CancellationToken cancellationToken = default)
    {
        return _context.CartItems
            .Where(item => item.CartId == cartId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await OrderQuery(tracking: false)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await OrderQuery(tracking: false)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return OrderQuery(tracking: false)
            .SingleOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
    }

    public Task<Order?> GetTrackedByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return OrderQuery(tracking: true)
            .SingleOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Order> OrderQuery(bool tracking)
    {
        var query = _context.Orders.Include(order => order.Items);
        return tracking ? query : query.AsNoTracking();
    }

    private sealed class EfOrderTransaction : IOrderTransaction
    {
        private readonly IDbContextTransaction _transaction;

        public EfOrderTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            return _transaction.CommitAsync(cancellationToken);
        }

        public ValueTask DisposeAsync() => _transaction.DisposeAsync();
    }
}
