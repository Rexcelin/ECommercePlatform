using ECommercePlatform.Api.Features.Carts;
using ECommercePlatform.Api.Features.Products;
using Moq;

namespace ECommercePlatform.Tests;

public class CartServiceTests
{
    [Fact]
    public async Task GetCartAsync_ReturnsEmptyCartWhenUserHasNoCart()
    {
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetForUserAsync(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cart?)null);
        var service = new CartService(carts.Object, new Mock<IProductRepository>().Object);

        var result = await service.GetCartAsync(8);

        Assert.True(result.Succeeded);
        Assert.Null(result.Value!.CartId);
        Assert.Empty(result.Value.Items);
        Assert.Equal(0m, result.Value.Total);
    }

    [Fact]
    public async Task AddItemAsync_UsesCurrentServerPriceAndAddsQuantity()
    {
        var product = CreateProduct(stock: 8, price: 12.50m);
        var cart = new Cart { CartId = 3, UserId = 7 };
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetOrCreateTrackedForUserAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        carts.Setup(repository => repository.AddItem(It.IsAny<CartItem>()))
            .Callback<CartItem>(item =>
            {
                item.Product = product;
                item.Cart = cart;
                cart.Items.Add(item);
            });
        carts.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        carts.Setup(repository => repository.GetForUserAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.AddItemAsync(7, new AddCartItemRequestDto
        {
            ProductId = 4,
            Quantity = 3
        });

        Assert.True(result.Succeeded);
        Assert.Equal(37.50m, result.Value!.Total);
        Assert.Equal(12.50m, result.Value.Items.Single().UnitPrice);
        Assert.Equal(3, result.Value.Items.Single().Quantity);
    }

    [Fact]
    public async Task AddItemAsync_IncrementsExistingItemWithinAvailableStock()
    {
        var product = CreateProduct(stock: 5, price: 10m);
        var cart = new Cart { CartId = 3, UserId = 7 };
        cart.Items.Add(new CartItem { CartId = 3, ProductId = 4, Quantity = 2, Product = product, Cart = cart });
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetOrCreateTrackedForUserAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        carts.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        carts.Setup(repository => repository.GetForUserAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.AddItemAsync(7, new AddCartItemRequestDto { ProductId = 4, Quantity = 3 });

        Assert.True(result.Succeeded);
        Assert.Equal(5, cart.Items.Single().Quantity);
        carts.Verify(repository => repository.AddItem(It.IsAny<CartItem>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_RejectsInactiveProduct()
    {
        var product = CreateProduct(stock: 5, price: 10m);
        product.IsActive = false;
        var carts = new Mock<ICartRepository>();
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.AddItemAsync(7, new AddCartItemRequestDto { ProductId = 4, Quantity = 1 });

        Assert.Equal(CartError.Unavailable, result.Error);
        carts.Verify(repository => repository.GetOrCreateTrackedForUserAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_RejectsQuantityAboveStock()
    {
        var product = CreateProduct(stock: 2, price: 10m);
        var carts = new Mock<ICartRepository>();
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.AddItemAsync(7, new AddCartItemRequestDto { ProductId = 4, Quantity = 3 });

        Assert.Equal(CartError.InsufficientStock, result.Error);
        carts.Verify(repository => repository.GetOrCreateTrackedForUserAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_RejectsMissingProduct()
    {
        var carts = new Mock<ICartRepository>();
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(999)).ReturnsAsync((Product?)null);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.AddItemAsync(7, new AddCartItemRequestDto { ProductId = 999, Quantity = 1 });

        Assert.Equal(CartError.ProductNotFound, result.Error);
    }

    [Fact]
    public async Task UpdateItemAsync_ValidatesAndSetsRequestedQuantity()
    {
        var product = CreateProduct(stock: 6, price: 2m);
        var cart = new Cart { CartId = 3, UserId = 7 };
        cart.Items.Add(new CartItem { CartId = 3, ProductId = 4, Quantity = 1, Product = product, Cart = cart });
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetTrackedForUserAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        carts.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        carts.Setup(repository => repository.GetForUserAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.UpdateItemAsync(7, 4, new UpdateCartItemRequestDto { Quantity = 4 });

        Assert.True(result.Succeeded);
        Assert.Equal(4, result.Value!.Items.Single().Quantity);
        Assert.Equal(8m, result.Value.Total);
    }

    [Fact]
    public async Task UpdateItemAsync_RejectsQuantityAboveStock()
    {
        var product = CreateProduct(stock: 2, price: 2m);
        var cart = new Cart { CartId = 3, UserId = 7 };
        cart.Items.Add(new CartItem { CartId = 3, ProductId = 4, Quantity = 1, Product = product, Cart = cart });
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetTrackedForUserAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        var products = new Mock<IProductRepository>();
        products.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        var service = new CartService(carts.Object, products.Object);

        var result = await service.UpdateItemAsync(7, 4, new UpdateCartItemRequestDto { Quantity = 3 });

        Assert.Equal(CartError.InsufficientStock, result.Error);
        Assert.Equal(1, cart.Items.Single().Quantity);
    }

    [Fact]
    public async Task RemoveItemAsync_RemovesOnlyTheUserCartItem()
    {
        var product = CreateProduct(stock: 5, price: 10m);
        var cart = new Cart { CartId = 3, UserId = 7 };
        var item = new CartItem { CartItemId = 6, CartId = 3, ProductId = 4, Quantity = 1, Product = product, Cart = cart };
        cart.Items.Add(item);
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetTrackedForUserAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        carts.Setup(repository => repository.RemoveItem(item)).Callback(() => cart.Items.Remove(item));
        carts.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        carts.Setup(repository => repository.GetForUserAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        var service = new CartService(carts.Object, new Mock<IProductRepository>().Object);

        var result = await service.RemoveItemAsync(7, 4);

        Assert.True(result.Succeeded);
        Assert.Empty(result.Value!.Items);
        carts.Verify(repository => repository.GetTrackedForUserAsync(7, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateItemAsync_ReturnsNotFoundWhenItemIsNotInUsersCart()
    {
        var carts = new Mock<ICartRepository>();
        carts.Setup(repository => repository.GetTrackedForUserAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Cart { CartId = 3, UserId = 7 });
        var service = new CartService(carts.Object, new Mock<IProductRepository>().Object);

        var result = await service.UpdateItemAsync(7, 4, new UpdateCartItemRequestDto { Quantity = 1 });

        Assert.Equal(CartError.ItemNotFound, result.Error);
    }

    private static Product CreateProduct(int stock, decimal price) => new()
    {
        ProductId = 4,
        ProductName = "Desk",
        Price = price,
        StockQuantity = stock,
        IsActive = true
    };
}
