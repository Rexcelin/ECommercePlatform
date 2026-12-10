using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Features.Orders;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/orders")]
public sealed class AdminOrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public AdminOrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllOrdersAsync(cancellationToken));
    }

    [HttpGet("{orderId:int}")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(int orderId, CancellationToken cancellationToken)
    {
        var result = await _service.GetAdminOrderAsync(orderId, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    [HttpPost("{orderId:int}/cancel")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelOrder(int orderId, CancellationToken cancellationToken)
    {
        var result = await _service.CancelOrderAsync(orderId, callerUserId: 0, isAdmin: true, cancellationToken);
        return result.Succeeded ? Ok(result.Value) : MapError(result.Error);
    }

    private IActionResult MapError(OrderError error)
    {
        return error switch
        {
            OrderError.Invalid => BadRequest(new { message = "The order request is invalid." }),
            OrderError.NotFound => NotFound(),
            OrderError.Conflict or OrderError.InsufficientStock or OrderError.ProductUnavailable =>
                Conflict(new { message = "The order cannot be completed in its current state." }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." })
        };
    }
}
