
using ECommercePlatform.Api.Features.Categories;
using Moq;
using System.Timers;
using Xunit;

namespace ECommercePlatform.Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsCategories()
    {
        // Arrange
        var categories = new List<Category>
        {
            new() { CategoryId = 1, Name = "Electronics" },
            new() { CategoryId = 2, Name = "Clothing" }
        };

        var mockService = new Mock<ICategoryService>();

        mockService
            .Setup(service => service.GetAllAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await mockService.Object.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);

        mockService.Verify(
            service => service.GetAllAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCategory()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            Name = "Electronics"
        };

        var mockService = new Mock<ICategoryService>();

        mockService
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(category);

        // Act
        var result = await mockService.Object.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Electronics", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenNotFound()
    {
        var mockService = new Mock<ICategoryService>();

        mockService
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((Category?)null);

        var result = await mockService.Object.GetByIdAsync(999);

        Assert.Null(result);
    }
}
