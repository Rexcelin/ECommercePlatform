using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Categories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.CategoryName)
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.CategoryId == id);
    }

    public Task<Category?> GetForUpdateAsync(int id)
    {
        return _context.Categories
            .FirstOrDefaultAsync(category => category.CategoryId == id);
    }

    public Task<bool> ExistsByNameAsync(string categoryName, int? exceptId = null)
    {
        return _context.Categories.AnyAsync(category =>
            category.CategoryName == categoryName &&
            (!exceptId.HasValue || category.CategoryId != exceptId.Value));
    }

    public Task<bool> HasProductsAsync(int categoryId)
    {
        return _context.Products.AnyAsync(product => product.CategoryId == categoryId);
    }

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}
