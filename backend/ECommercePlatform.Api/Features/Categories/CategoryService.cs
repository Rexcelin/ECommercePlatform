
using ECommercePlatform.Api.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CategoryResponseDto>> GetAllCategoriesAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(ToResponse).ToArray();
    }

    public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category is null ? null : ToResponse(category);
    }

    public async Task<OperationResult<CategoryResponseDto>> CreateCategoryAsync(CategoryRequestDto request)
    {
        var name = request.CategoryName?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || request.Description?.Length > 500)
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Invalid);
        }

        if (await _repository.ExistsByNameAsync(name))
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Conflict);
        }

        var category = new Category
        {
            CategoryName = name,
            Description = request.Description,
            IsActive = request.IsActive
        };

        try
        {
            await _repository.AddAsync(category);
            return OperationResult<CategoryResponseDto>.Success(ToResponse(category));
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsUniqueConstraintViolation(exception))
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Conflict);
        }
        catch (DbUpdateException)
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Persistence);
        }
    }

    public async Task<OperationResult<CategoryResponseDto>> UpdateCategoryAsync(int id, CategoryRequestDto request)
    {
        var category = await _repository.GetForUpdateAsync(id);
        if (category is null)
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.NotFound);
        }

        var name = request.CategoryName?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || request.Description?.Length > 500)
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Invalid);
        }

        if (await _repository.ExistsByNameAsync(name, id))
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Conflict);
        }

        category.CategoryName = name;
        category.Description = request.Description;
        category.IsActive = request.IsActive;

        try
        {
            await _repository.SaveChangesAsync();
            return OperationResult<CategoryResponseDto>.Success(ToResponse(category));
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsUniqueConstraintViolation(exception))
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Conflict);
        }
        catch (DbUpdateException)
        {
            return OperationResult<CategoryResponseDto>.Failure(OperationError.Persistence);
        }
    }

    public async Task<OperationResult<bool>> DeleteCategoryAsync(int id)
    {
        var category = await _repository.GetForUpdateAsync(id);
        if (category is null)
        {
            return OperationResult<bool>.Failure(OperationError.NotFound);
        }

        if (await _repository.HasProductsAsync(id))
        {
            return OperationResult<bool>.Failure(OperationError.Conflict);
        }

        try
        {
            await _repository.DeleteAsync(category);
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

    private static CategoryResponseDto ToResponse(Category category)
    {
        return new CategoryResponseDto(
            category.CategoryId,
            category.CategoryName,
            category.Description,
            category.IsActive);
    }
}
