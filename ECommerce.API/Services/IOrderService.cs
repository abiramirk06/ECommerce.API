
using ECommerce.API.DTOs.Orders;

namespace ECommerce.API.Services;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(
    CheckoutRequestDto request, int userId);

    Task<List<OrderResponseDto>> GetUserOrdersAsync(int userId);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();

    Task<OrderResponseDto?> GetOrderByIdAsync(int orderId, int userId);
    Task<bool> CancelOrderAsync(int orderId, int userId);
    Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);
}

