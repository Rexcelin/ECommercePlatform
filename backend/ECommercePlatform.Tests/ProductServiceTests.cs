using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Features.Shared;
using Moq;

namespace ECommercePlatform.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllProductsAsync_ReturnsExpectedList()
    {
        var products = new List<Product>
        {
            new() { ProductId = 1, ProductName = "Desk", Price = 100, CategoryId = 2 },
            new() { ProductId = 2, ProductName = "Chair", Price = 50, CategoryId = 2 }
        };
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(products);
        var service = new ProductService(productRepository.Object, new Mock<ICategoryRepository>().Object);

        var result = await service.GetAllProductsAsync();

        Assert.Equal(new[] { "Desk", "Chair" }, result.Select(product => product.ProductName));
        productRepository.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetProductByIdAsync_ReturnsProduct()
    {
        var product = new Product { ProductId = 4, ProductName = "Desk", Price = 100, CategoryId = 2 };
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new ProductService(productRepository.Object, new Mock<ICategoryRepository>().Object);

        var result = await service.GetProductByIdAsync(4);

        Assert.NotNull(result);
        Assert.Equal("Desk", result.ProductName);
        Assert.Equal(100, result.Price);
    }

    [Fact]
    public async Task GetProductByIdAsync_ReturnsNullWhenNotFound()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((Product?)null);
        var service = new ProductService(productRepository.Object, new Mock<ICategoryRepository>().Object);

        var result = await service.GetProductByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateProductAsync_CreatesProduct()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2, CategoryName = "Office" });
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(product => product.ProductId = 9)
            .Returns(Task.CompletedTask);
        var service = new ProductService(productRepository.Object, categoryRepository.Object);

        var result = await service.CreateProductAsync(new ProductRequestDto
        {
            ProductName = "Desk",
            Description = "Standing desk",
            Price = 250.50m,
            CategoryId = 2
        });

        Assert.True(result.Succeeded);
        Assert.Equal(9, result.Value!.ProductId);
        Assert.Equal("Desk", result.Value.ProductName);
        Assert.Equal(2, result.Value.CategoryId);
        productRepository.Verify(repo => repo.AddAsync(It.Is<Product>(product => !string.IsNullOrWhiteSpace(product.SKU))), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_RejectsInvalidPrice()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var service = new ProductService(productRepository.Object, categoryRepository.Object);

        var result = await service.CreateProductAsync(new ProductRequestDto
        {
            ProductName = "Desk",
            Price = 0,
            CategoryId = 2
        });

        Assert.Equal(OperationError.Invalid, result.Error);
        categoryRepository.Verify(repo => repo.GetByIdAsync(It.IsAny<int>()), Times.Never);
        productRepository.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_RejectsMissingCategory()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((Category?)null);
        var productRepository = new Mock<IProductRepository>();
        var service = new ProductService(productRepository.Object, categoryRepository.Object);

        var result = await service.CreateProductAsync(new ProductRequestDto
        {
            ProductName = "Desk",
            Price = 100,
            CategoryId = 999
        });

        Assert.Equal(OperationError.Invalid, result.Error);
        productRepository.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProductAsync_UpdatesExistingProduct()
    {
        var product = new Product { ProductId = 5, ProductName = "Old", Price = 10, CategoryId = 2 };
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetForUpdateAsync(5)).ReturnsAsync(product);
        productRepository.Setup(repo => repo.SaveChangesAsync()).Returns(Task.CompletedTask);
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(new Category { CategoryId = 2, CategoryName = "Office" });
        var service = new ProductService(productRepository.Object, categoryRepository.Object);

        var result = await service.UpdateProductAsync(5, new ProductRequestDto
        {
            ProductName = "Updated Desk",
            Price = 100,
            CategoryId = 2,
            IsActive = false
        });

        Assert.True(result.Succeeded);
        Assert.Equal("Updated Desk", product.ProductName);
        Assert.False(product.IsActive);
        productRepository.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_DeletesProduct()
    {
        var product = new Product { ProductId = 5, ProductName = "Desk", Price = 100, CategoryId = 2 };
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetForUpdateAsync(5)).ReturnsAsync(product);
        productRepository.Setup(repo => repo.DeleteAsync(product)).Returns(Task.CompletedTask);
        var service = new ProductService(productRepository.Object, new Mock<ICategoryRepository>().Object);

        var result = await service.DeleteProductAsync(5);

        Assert.True(result.Succeeded);
        productRepository.Verify(repo => repo.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_RejectsProductReferencedByCart()
    {
        var product = new Product { ProductId = 5, ProductName = "Desk", Price = 100, CategoryId = 2 };
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(repo => repo.GetForUpdateAsync(5)).ReturnsAsync(product);
        productRepository.Setup(repo => repo.HasCartItemsAsync(5)).ReturnsAsync(true);
        var service = new ProductService(productRepository.Object, new Mock<ICategoryRepository>().Object);

        var result = await service.DeleteProductAsync(5);

        Assert.Equal(OperationError.Conflict, result.Error);
        productRepository.Verify(repo => repo.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }
}
