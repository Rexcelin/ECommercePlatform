using System.Security.Claims;
using ECommercePlatform.Api.Features.Carts;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECommercePlatform.Tests;

public class CartControllerTests
{
    [Fact]
    public async Task GetCart_UsesAuthenticatedSubjectAsOwner()
    {
        var service = new Mock<ICartService>();
        service.Setup(cartService => cartService.GetCartAsync(17, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CartResult<CartResponseDto>.Success(
                new CartResponseDto(null, Array.Empty<CartItemResponseDto>(), 0m)));
        var controller = new CartController(service.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim("sub", "17"), new Claim("role", UserRoles.Customer) },
                        "Bearer"))
                }
            }
        };

        var result = await controller.GetCart(CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        service.Verify(cartService => cartService.GetCartAsync(17, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CartController_RequiresCustomerRole()
    {
        var authorize = typeof(CartController).GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal(UserRoles.Customer, authorize.Roles);
    }
}
