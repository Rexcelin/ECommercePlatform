using System.Security.Claims;
using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace ECommercePlatform.Tests;

public class AuthorizationTests
{
    [Theory]
    [InlineData(typeof(CategoriesController), nameof(CategoriesController.CreateCategory))]
    [InlineData(typeof(CategoriesController), nameof(CategoriesController.UpdateCategory))]
    [InlineData(typeof(CategoriesController), nameof(CategoriesController.DeleteCategory))]
    [InlineData(typeof(ProductsController), nameof(ProductsController.CreateProduct))]
    [InlineData(typeof(ProductsController), nameof(ProductsController.UpdateProduct))]
    [InlineData(typeof(ProductsController), nameof(ProductsController.DeleteProduct))]
    public void ManagementActions_RequireAdminRole(Type controllerType, string methodName)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);

        var authorize = method!.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorize);
        Assert.Equal(UserRoles.Admin, authorize!.Roles);
    }

    [Theory]
    [InlineData(typeof(CategoriesController), nameof(CategoriesController.GetAllCategories))]
    [InlineData(typeof(CategoriesController), nameof(CategoriesController.GetCategoryById))]
    [InlineData(typeof(ProductsController), nameof(ProductsController.GetAllProducts))]
    [InlineData(typeof(ProductsController), nameof(ProductsController.GetProductById))]
    public void ReadActions_RemainPublic(Type controllerType, string methodName)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);
        Assert.Empty(method!.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true));
    }

    [Fact]
    public async Task CustomerPrincipal_DoesNotSatisfyAdminRoleRequirement()
    {
        using var provider = new ServiceCollection()
            .AddLogging()
            .AddAuthorization()
            .BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();
        var policy = new AuthorizationPolicyBuilder()
            .RequireRole(UserRoles.Admin)
            .Build();
        var customer = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim("role", UserRoles.Customer) },
            authenticationType: "Bearer",
            nameType: "name",
            roleType: "role"));

        var result = await authorization.AuthorizeAsync(customer, policy);

        Assert.False(result.Succeeded);
    }
}
