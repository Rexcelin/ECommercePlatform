using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Shared;
using Moq;

namespace ECommercePlatform.Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task GetAllCategoriesAsync_ReturnsExpectedList()
    {
        var categories = new List<Category>
        {
            new() { CategoryId = 1, CategoryName = "Electronics" },
            new() { CategoryId = 2, CategoryName = "Clothing" }
        };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(categories);
        var service = new CategoryService(repository.Object);

        var result = await service.GetAllCategoriesAsync();

        Assert.Equal(new[] { "Electronics", "Clothing" }, result.Select(category => category.CategoryName));
        repository.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ReturnsCategory()
    {
        var category = new Category { CategoryId = 1, CategoryName = "Electronics", IsActive = true };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(category);
        var service = new CategoryService(repository.Object);

        var result = await service.GetCategoryByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ReturnsNullWhenNotFound()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((Category?)null);
        var service = new CategoryService(repository.Object);

        var result = await service.GetCategoryByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCategoryAsync_CreatesCategory()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.ExistsByNameAsync("Books", null)).ReturnsAsync(false);
        repository.Setup(repo => repo.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(category => category.CategoryId = 5)
            .Returns(Task.CompletedTask);
        var service = new CategoryService(repository.Object);

        var result = await service.CreateCategoryAsync(new CategoryRequestDto { CategoryName = " Books " });

        Assert.True(result.Succeeded);
        Assert.Equal(5, result.Value!.CategoryId);
        Assert.Equal("Books", result.Value.CategoryName);
    }

    [Fact]
    public async Task CreateCategoryAsync_RejectsDuplicateName()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.ExistsByNameAsync("Books", null)).ReturnsAsync(true);
        var service = new CategoryService(repository.Object);

        var result = await service.CreateCategoryAsync(new CategoryRequestDto { CategoryName = "Books" });

        Assert.Equal(OperationError.Conflict, result.Error);
        repository.Verify(repo => repo.AddAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCategoryAsync_UpdatesExistingCategory()
    {
        var category = new Category { CategoryId = 8, CategoryName = "Old" };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetForUpdateAsync(8)).ReturnsAsync(category);
        repository.Setup(repo => repo.ExistsByNameAsync("New", 8)).ReturnsAsync(false);
        repository.Setup(repo => repo.SaveChangesAsync()).Returns(Task.CompletedTask);
        var service = new CategoryService(repository.Object);

        var result = await service.UpdateCategoryAsync(8, new CategoryRequestDto { CategoryName = "New" });

        Assert.True(result.Succeeded);
        Assert.Equal("New", category.CategoryName);
        repository.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_DeletesCategoryWithoutProducts()
    {
        var category = new Category { CategoryId = 3, CategoryName = "Empty" };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetForUpdateAsync(3)).ReturnsAsync(category);
        repository.Setup(repo => repo.HasProductsAsync(3)).ReturnsAsync(false);
        repository.Setup(repo => repo.DeleteAsync(category)).Returns(Task.CompletedTask);
        var service = new CategoryService(repository.Object);

        var result = await service.DeleteCategoryAsync(3);

        Assert.True(result.Succeeded);
        repository.Verify(repo => repo.DeleteAsync(category), Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_RejectsCategoryWithProducts()
    {
        var category = new Category { CategoryId = 3, CategoryName = "InUse" };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetForUpdateAsync(3)).ReturnsAsync(category);
        repository.Setup(repo => repo.HasProductsAsync(3)).ReturnsAsync(true);
        var service = new CategoryService(repository.Object);

        var result = await service.DeleteCategoryAsync(3);

        Assert.Equal(OperationError.Conflict, result.Error);
        repository.Verify(repo => repo.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }
}
