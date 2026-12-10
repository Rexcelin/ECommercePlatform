using System.Security.Claims;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Features.Carts;

[ApiController]
[Authorize(Roles = UserRoles.Customer)]
[Route("api/cart")]
public sealed class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.GetCartAsync(userId, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddItem(AddCartItemRequestDto request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.AddItemAsync(userId, request, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    [HttpPut("items/{productId:int}")]
    [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateItem(int productId, UpdateCartItemRequestDto request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.UpdateItemAsync(userId, productId, request, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    [HttpDelete("items/{productId:int}")]
    [ProducesResponseType(typeof(CartResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(int productId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.RemoveItemAsync(userId, productId, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    private bool TryGetUserId(out int userId)
    {
        return int.TryParse(User.FindFirstValue("sub"), out userId) && userId > 0;
    }

    private IActionResult MapError(CartError error)
    {
        return error switch
        {
            CartError.Invalid => BadRequest(new { message = "The cart request is invalid." }),
            CartError.ProductNotFound or CartError.ItemNotFound => NotFound(),
            CartError.Unavailable => Conflict(new { message = "The product is not available." }),
            CartError.InsufficientStock => Conflict(new { message = "The requested quantity exceeds available stock." }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." })
        };
    }
}
