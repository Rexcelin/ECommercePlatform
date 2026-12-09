using ECommercePlatform.Api.Features.Shared;

namespace ECommercePlatform.Api.Features.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponseDto>> GetAllProductsAsync();

    Task<ProductResponseDto?> GetProductByIdAsync(int id);

    Task<OperationResult<ProductResponseDto>> CreateProductAsync(ProductRequestDto request);

    Task<OperationResult<ProductResponseDto>> UpdateProductAsync(int id, ProductRequestDto request);

    Task<OperationResult<bool>> DeleteProductAsync(int id);
}
