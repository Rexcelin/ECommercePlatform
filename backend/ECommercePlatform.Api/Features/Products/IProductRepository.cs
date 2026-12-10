namespace ECommercePlatform.Api.Features.Products;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product?> GetForUpdateAsync(int id);

    Task<bool> HasCartItemsAsync(int productId);

    Task AddAsync(Product product);

    Task SaveChangesAsync();

    Task DeleteAsync(Product product);
}
