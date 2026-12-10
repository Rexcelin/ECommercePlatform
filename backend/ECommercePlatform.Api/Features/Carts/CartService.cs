using ECommercePlatform.Api.Features.Products;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Carts;

public sealed class CartService : ICartService
{
    private readonly ICartRepository _carts;
    private readonly IProductRepository _products;

    public CartService(ICartRepository carts, IProductRepository products)
    {
        _carts = carts;
        _products = products;
    }

    public async Task<CartResult<CartResponseDto>> GetCartAsync(int userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Invalid);
        }

        var cart = await _carts.GetForUserAsync(userId, cancellationToken);
        return CartResult<CartResponseDto>.Success(ToResponse(cart));
    }

    public async Task<CartResult<CartResponseDto>> AddItemAsync(
        int userId,
        AddCartItemRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0 || request.ProductId <= 0 || request.Quantity <= 0)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Invalid);
        }

        var product = await _products.GetByIdAsync(request.ProductId);
        if (product is null)
        {
            return CartResult<CartResponseDto>.Failure(CartError.ProductNotFound);
        }

        if (!product.IsActive)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Unavailable);
        }

        if (request.Quantity > product.StockQuantity)
        {
            return CartResult<CartResponseDto>.Failure(CartError.InsufficientStock);
        }

        try
        {
            var cart = await _carts.GetOrCreateTrackedForUserAsync(userId, cancellationToken);
            var item = cart.Items.SingleOrDefault(cartItem => cartItem.ProductId == product.ProductId);
            if (item is null)
            {
                _carts.AddItem(new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = product.ProductId,
                    Quantity = request.Quantity
                });
            }
            else
            {
                if ((long)item.Quantity + request.Quantity > product.StockQuantity)
                {
                    return CartResult<CartResponseDto>.Failure(CartError.InsufficientStock);
                }

                item.Quantity += request.Quantity;
            }

            await _carts.SaveChangesAsync(cancellationToken);
            return await GetCartAsync(userId, cancellationToken);
        }
        catch (DbUpdateException)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Persistence);
        }
    }

    public async Task<CartResult<CartResponseDto>> UpdateItemAsync(
        int userId,
        int productId,
        UpdateCartItemRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0 || productId <= 0 || request.Quantity <= 0)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Invalid);
        }

        var cart = await _carts.GetTrackedForUserAsync(userId, cancellationToken);
        var item = cart?.Items.SingleOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is null)
        {
            return CartResult<CartResponseDto>.Failure(CartError.ItemNotFound);
        }

        var product = await _products.GetByIdAsync(productId);
        if (product is null)
        {
            return CartResult<CartResponseDto>.Failure(CartError.ProductNotFound);
        }

        if (!product.IsActive)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Unavailable);
        }

        if (request.Quantity > product.StockQuantity)
        {
            return CartResult<CartResponseDto>.Failure(CartError.InsufficientStock);
        }

        item.Quantity = request.Quantity;
        try
        {
            await _carts.SaveChangesAsync(cancellationToken);
            return await GetCartAsync(userId, cancellationToken);
        }
        catch (DbUpdateException)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Persistence);
        }
    }

    public async Task<CartResult<CartResponseDto>> RemoveItemAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0 || productId <= 0)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Invalid);
        }

        var cart = await _carts.GetTrackedForUserAsync(userId, cancellationToken);
        var item = cart?.Items.SingleOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is null)
        {
            return CartResult<CartResponseDto>.Failure(CartError.ItemNotFound);
        }

        _carts.RemoveItem(item);
        try
        {
            await _carts.SaveChangesAsync(cancellationToken);
            return await GetCartAsync(userId, cancellationToken);
        }
        catch (DbUpdateException)
        {
            return CartResult<CartResponseDto>.Failure(CartError.Persistence);
        }
    }

    private static CartResponseDto ToResponse(Cart? cart)
    {
        if (cart is null)
        {
            return new CartResponseDto(null, Array.Empty<CartItemResponseDto>(), 0m);
        }

        var items = cart.Items
            .OrderBy(item => item.Product.ProductName)
            .Select(item => new CartItemResponseDto(
                item.ProductId,
                item.Product.ProductName,
                item.Quantity,
                item.Product.Price,
                item.Product.Price * item.Quantity,
                item.Product.StockQuantity,
                item.Product.IsActive && item.Product.StockQuantity >= item.Quantity))
            .ToArray();

        return new CartResponseDto(cart.CartId, items, items.Sum(item => item.LineTotal));
    }
}
