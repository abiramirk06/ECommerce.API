
using ECommerce.API.DTOs;
using ECommerce.API.DTOs.Orders;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace ECommerce.API.Controllers;



[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromBody] CheckoutRequestDto request)
    {
        try
        {
            var userIdClaim = User.FindFirstValue(
    ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var result = await _orderService.CheckoutAsync(
                request, userId);

            return CreatedAtAction(
                nameof(Checkout),
                new { id = result.OrderId },
                ApiResponseHelper.Success(
                    result,
                    "Order placed successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
    }

    [HttpGet("my-orders")]
    public async Task<IActionResult> GetUserOrders()
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var orders = await _orderService.GetUserOrdersAsync(userId);

        return Ok(ApiResponseHelper.Success(
            orders, "Order history retrieved successfully."));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return Ok(ApiResponseHelper.Success(
            orders,
            "All orders retrieved successfully."));
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var order = await _orderService.GetOrderByIdAsync(
            orderId, userId);

        if (order == null)
            return NotFound(new
            {
                success = false,
                message = "Order not found.",
                data = (object?)null
            });

        return Ok(ApiResponseHelper.Success(
            order, "Order details retrieved successfully."));
    }

    [HttpPut("{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(int orderId)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            await _orderService.CancelOrderAsync(orderId, userId);

            return Ok(ApiResponseHelper.Success(
                true, "Order cancelled successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpPut("{orderId}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        int orderId,
        [FromBody] UpdateOrderStatusDto request)
    {
        try
        {
            await _orderService.UpdateOrderStatusAsync(
                orderId, request.OrderStatus);

            return Ok(ApiResponseHelper.Success(
                true, "Order status updated successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
    }


}
