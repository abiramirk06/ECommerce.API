
using ECommerce.API.DTOs;
using ECommerce.API.DTOs.Orders;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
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
            var result = await _orderService.CheckoutAsync(request);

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


    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserOrders(int userId)
    {
        var orders = await _orderService.GetUserOrdersAsync(userId);

        return Ok(ApiResponseHelper.Success(
            orders, "Order history retrieved successfully."));
    }

    [HttpGet("{orderId}/user/{userId}")]
    public async Task<IActionResult> GetOrderById(int orderId, int userId)
    {
        var order = await _orderService.GetOrderByIdAsync(orderId, userId);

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


    [HttpPut("{orderId}/cancel/{userId}")]
    public async Task<IActionResult> CancelOrder(int orderId, int userId)
    {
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
