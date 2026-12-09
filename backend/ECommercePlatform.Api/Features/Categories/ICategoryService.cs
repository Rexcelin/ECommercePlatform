
using ECommercePlatform.Api.Features.Shared;

namespace ECommercePlatform.Api.Features.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponseDto>> GetAllCategoriesAsync();

    Task<CategoryResponseDto?> GetCategoryByIdAsync(int id);

    Task<OperationResult<CategoryResponseDto>> CreateCategoryAsync(CategoryRequestDto request);

    Task<OperationResult<CategoryResponseDto>> UpdateCategoryAsync(int id, CategoryRequestDto request);

    Task<OperationResult<bool>> DeleteCategoryAsync(int id);
}
