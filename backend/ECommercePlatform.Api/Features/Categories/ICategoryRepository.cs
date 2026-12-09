namespace ECommercePlatform.Api.Features.Categories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category?> GetForUpdateAsync(int id);

    Task<bool> ExistsByNameAsync(string categoryName, int? exceptId = null);

    Task<bool> HasProductsAsync(int categoryId);

    Task AddAsync(Category category);

    Task SaveChangesAsync();

    Task DeleteAsync(Category category);
}
