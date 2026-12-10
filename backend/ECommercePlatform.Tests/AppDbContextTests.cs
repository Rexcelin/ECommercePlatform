
using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Carts;
using ECommercePlatform.Api.Features.Orders;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Features.Users;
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
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var result = await context.Categories
            .FirstOrDefaultAsync();

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task CanAddProductWithCategory()
    {
        using var context = CreateContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductName = "Laptop",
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
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal(category.CategoryId, result.CategoryId);
    }

    [Fact]
    public void UserModel_HasUniqueNormalizedEmailIndex()
    {
        using var context = CreateContext();

        var user = context.Model.FindEntityType(typeof(User));
        Assert.NotNull(user);
        Assert.NotNull(user!.FindPrimaryKey());
        Assert.Contains(user.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(User.NormalizedEmail) }));
        Assert.NotNull(user.FindProperty(nameof(User.PasswordHash)));
        Assert.NotNull(user.FindProperty(nameof(User.Role)));
        Assert.NotNull(user.FindProperty(nameof(User.IsActive)));
    }

    [Fact]
    public void CartModel_HasOwnerAndItemConstraints()
    {
        using var context = CreateContext();

        var cart = context.Model.FindEntityType(typeof(Cart));
        var cartItem = context.Model.FindEntityType(typeof(CartItem));
        Assert.NotNull(cart);
        Assert.NotNull(cartItem);
        Assert.Contains(cart!.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(Cart.UserId) }));
        Assert.Contains(cartItem!.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(CartItem.CartId), nameof(CartItem.ProductId) }));
        Assert.Contains(cart.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(User));
        Assert.Contains(cartItem.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Cart));
        Assert.Contains(cartItem.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Product));
    }

    [Fact]
    public void OrderModel_HasKeysAndExpectedRelationships()
    {
        using var context = CreateContext();

        var order = context.Model.FindEntityType(typeof(Order));
        var orderItem = context.Model.FindEntityType(typeof(OrderItem));
        Assert.NotNull(order);
        Assert.NotNull(orderItem);
        Assert.Equal(nameof(Order.OrderId), order!.FindPrimaryKey()!.Properties.Single().Name);
        Assert.Equal(nameof(OrderItem.OrderItemId), orderItem!.FindPrimaryKey()!.Properties.Single().Name);
        Assert.Contains(order.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(User));
        Assert.Contains(orderItem.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Order));
        Assert.Contains(orderItem.GetForeignKeys(), foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(Product));
        Assert.Contains(orderItem.GetProperties(), property => property.Name == nameof(OrderItem.UnitPriceAtPurchase));
    }
}
