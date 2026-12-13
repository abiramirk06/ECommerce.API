
using ECommerce.API.Data;
using ECommerce.API.DTOs.Orders;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponseDto> CheckoutAsync(
     CheckoutRequestDto request, int userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var user = await _context.Users
    .FirstOrDefaultAsync(u =>
        u.UserId == userId && u.IsActive);

            if (user == null)
                throw new InvalidOperationException("User not found or inactive.");

            if (request.Items == null || !request.Items.Any())
                throw new InvalidOperationException("Cart is empty.");

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                DeliveryAddress = request.DeliveryAddress,
                OrderStatus = "Pending",
                TotalAmount = 0
            };

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                    throw new InvalidOperationException("Invalid product quantity.");

                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);

                if (product == null)
                    throw new InvalidOperationException(
                        $"Product {item.ProductId} not found.");

                var inventory = await _context.Inventories
    .FirstOrDefaultAsync(i => i.ProductId == product.ProductId);

                if (inventory == null)
                    throw new InvalidOperationException(
                        $"Inventory not found for {product.ProductName}.");

                if (inventory.AvailableStock < item.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}.");

                var orderItem = new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                order.OrderItems.Add(orderItem);

                order.TotalAmount += product.Price * item.Quantity;

                inventory.AvailableStock -= item.Quantity;
                inventory.LastUpdated = DateTime.UtcNow;
            }

            var payment = new Payment
            {
                PaymentMethod = request.PaymentMethod,
                Amount = order.TotalAmount,
                PaymentStatus = "Success"
            };

            order.Payment = payment;

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                PaymentStatus = payment.PaymentStatus,
                DeliveryAddress = order.DeliveryAddress,

                Items = order.OrderItems.Select(item =>
                    new OrderItemResponseDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product?.ProductName ?? string.Empty,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        SubTotal = item.UnitPrice * item.Quantity
                    }).ToList()
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task<List<OrderResponseDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapOrderToResponse).ToList();
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapOrderToResponse).ToList();
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(
        int orderId, int userId)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId && o.UserId == userId);

        return order == null ? null : MapOrderToResponse(order);
    }

    private static OrderResponseDto MapOrderToResponse(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            PaymentStatus = order.Payment?.PaymentStatus ?? "Not Available",
            DeliveryAddress = order.DeliveryAddress,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product?.ProductName ?? string.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.UnitPrice * item.Quantity
                }).ToList()
        };
    }


    public async Task<bool> CancelOrderAsync(int orderId, int userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId && o.UserId == userId);

            if (order == null)
                throw new InvalidOperationException("Order not found.");

            if (order.OrderStatus != "Pending" &&
                order.OrderStatus != "Confirmed")
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            foreach (var item in order.OrderItems)
            {
                var inventory = await _context.Inventories
     .FirstOrDefaultAsync(i => i.ProductId == item.ProductId);

                if (inventory != null)
                {
                    inventory.AvailableStock += item.Quantity;
                    inventory.LastUpdated = DateTime.UtcNow;
                }
            }

            order.OrderStatus = "Cancelled";

            if (order.Payment != null)
            {
                order.Payment.PaymentStatus = "RefundPending";
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task<bool> UpdateOrderStatusAsync(
        int orderId, string newStatus)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null)
            throw new InvalidOperationException("Order not found.");

        var allowedStatuses = new[]
        {
        "Confirmed",
        "Shipped",
        "Delivered"
    };

        if (!allowedStatuses.Contains(newStatus))
            throw new InvalidOperationException("Invalid order status.");

        var validTransition =
            (order.OrderStatus == "Pending" && newStatus == "Confirmed") ||
            (order.OrderStatus == "Confirmed" && newStatus == "Shipped") ||
            (order.OrderStatus == "Shipped" && newStatus == "Delivered");

        if (!validTransition)
            throw new InvalidOperationException(
                "Invalid order status transition.");

        order.OrderStatus = newStatus;

        await _context.SaveChangesAsync();

        return true;
    }



}
