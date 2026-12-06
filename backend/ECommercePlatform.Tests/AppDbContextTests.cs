
using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommercePlatform.Tests;

public class AppDbContextTests
{
    private AppDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CanAddCategory()
    {
        using var context = CreateContext();

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var result = await context.Categories
            .FirstOrDefaultAsync();

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.Name);
    }

    [Fact]
    public async Task CanAddProductWithCategory()
    {
        using var context = CreateContext();

        var category = new Category
        {
            Name = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Laptop",
            SKU = "LAP001",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);

        await context.SaveChangesAsync();

        var result = await context.Products
            .FirstOrDefaultAsync();

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.Name);
        Assert.Equal(category.CategoryId, result.CategoryId);
    }
}
