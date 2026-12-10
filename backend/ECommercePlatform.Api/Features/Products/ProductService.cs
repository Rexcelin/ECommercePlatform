using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public ProductService(IProductRepository products, ICategoryRepository categories)
    {
        _products = products;
        _categories = categories;
    }

    public async Task<IReadOnlyList<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _products.GetAllAsync();
        return products.Select(ToResponse).ToArray();
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? null : ToResponse(product);
    }

    public async Task<OperationResult<ProductResponseDto>> CreateProductAsync(ProductRequestDto request)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return OperationResult<ProductResponseDto>.Failure(validationError.Value);
        }

        if (await _categories.GetByIdAsync(request.CategoryId) is null)
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Invalid);
        }

        var product = new Product
        {
            ProductName = request.ProductName.Trim(),
            SKU = $"AUTO-{Guid.NewGuid():N}",
            Description = request.Description,
            Price = request.Price,
            CategoryId = request.CategoryId,
            IsActive = request.IsActive
        };

        try
        {
            await _products.AddAsync(product);
            return OperationResult<ProductResponseDto>.Success(ToResponse(product));
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsForeignKeyViolation(exception))
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Conflict);
        }
        catch (DbUpdateException)
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Persistence);
        }
    }

    public async Task<OperationResult<ProductResponseDto>> UpdateProductAsync(int id, ProductRequestDto request)
    {
        var product = await _products.GetForUpdateAsync(id);
        if (product is null)
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.NotFound);
        }

        var validationError = Validate(request);
        if (validationError is not null)
        {
            return OperationResult<ProductResponseDto>.Failure(validationError.Value);
        }

        if (await _categories.GetByIdAsync(request.CategoryId) is null)
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Invalid);
        }

        product.ProductName = request.ProductName.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        product.IsActive = request.IsActive;

        try
        {
            await _products.SaveChangesAsync();
            return OperationResult<ProductResponseDto>.Success(ToResponse(product));
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsForeignKeyViolation(exception))
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Conflict);
        }
        catch (DbUpdateException)
        {
            return OperationResult<ProductResponseDto>.Failure(OperationError.Persistence);
        }
    }

    public async Task<OperationResult<bool>> DeleteProductAsync(int id)
    {
        var product = await _products.GetForUpdateAsync(id);
        if (product is null)
        {
            return OperationResult<bool>.Failure(OperationError.NotFound);
        }

        if (await _products.HasCartItemsAsync(id))
        {
            return OperationResult<bool>.Failure(OperationError.Conflict);
        }

        try
        {
            await _products.DeleteAsync(product);
            return OperationResult<bool>.Success(true);
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsForeignKeyViolation(exception))
        {
            return OperationResult<bool>.Failure(OperationError.Conflict);
        }
        catch (DbUpdateException)
        {
            return OperationResult<bool>.Failure(OperationError.Persistence);
        }
    }

    private static OperationError? Validate(ProductRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductName) || request.ProductName.Trim().Length > 150)
        {
            return OperationError.Invalid;
        }

        if (request.Description?.Length > 500 || request.Price <= 0 ||
            request.Price > 9999999999999999.99m || request.CategoryId <= 0)
        {
            return OperationError.Invalid;
        }

        return null;
    }

    private static ProductResponseDto ToResponse(Product product)
    {
        return new ProductResponseDto(
            product.ProductId,
            product.ProductName,
            product.Description,
            product.Price,
            product.CategoryId,
            product.IsActive);
    }
}
