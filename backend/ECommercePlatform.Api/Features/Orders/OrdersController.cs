using System.Security.Claims;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Features.Orders;

[ApiController]
[Authorize(Roles = UserRoles.Customer)]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost("checkout")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.CheckoutAsync(userId, cancellationToken);
        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : MapError(result.Error);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyOrders(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await _service.GetMyOrdersAsync(userId, cancellationToken));
    }

    [HttpGet("{orderId:int}")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyOrder(int orderId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.GetMyOrderAsync(userId, orderId, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    [HttpPost("{orderId:int}/cancel")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelOrder(int orderId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _service.CancelOrderAsync(orderId, userId, isAdmin: false, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    private bool TryGetUserId(out int userId)
    {
        return int.TryParse(User.FindFirstValue("sub"), out userId) && userId > 0;
    }

    private IActionResult MapError(OrderError error)
    {
        return error switch
        {
            OrderError.Invalid => BadRequest(new { message = "The order request is invalid." }),
            OrderError.NotFound => NotFound(),
            OrderError.CartEmpty or OrderError.Conflict or OrderError.ProductUnavailable or OrderError.InsufficientStock =>
                Conflict(new { message = "The order cannot be completed in its current state." }),
            OrderError.TotalLimitExceeded => UnprocessableEntity(new { message = "The order total exceeds the supported limit." }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." })
        };
    }
}
