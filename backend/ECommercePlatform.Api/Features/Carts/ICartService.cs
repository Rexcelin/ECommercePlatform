namespace ECommercePlatform.Api.Features.Carts;

public interface ICartService
{
    Task<CartResult<CartResponseDto>> GetCartAsync(int userId, CancellationToken cancellationToken = default);

    Task<CartResult<CartResponseDto>> AddItemAsync(int userId, AddCartItemRequestDto request, CancellationToken cancellationToken = default);

    Task<CartResult<CartResponseDto>> UpdateItemAsync(int userId, int productId, UpdateCartItemRequestDto request, CancellationToken cancellationToken = default);

    Task<CartResult<CartResponseDto>> RemoveItemAsync(int userId, int productId, CancellationToken cancellationToken = default);
}
