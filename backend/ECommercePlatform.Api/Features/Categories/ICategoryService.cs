
namespace ECommercePlatform.Api.Features.Categories;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);
}
