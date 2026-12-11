
using ECommerce.API.Data;
using ECommerce.API.DTOs.Orders;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace ECommerce.API.Tests;

public class OrderServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w =>
                w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new AppDbContext(options);
    }

    private async Task SeedData(AppDbContext context)
    {
        context.Users.Add(new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = true
        });

        context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                StockQuantity = 10
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Mouse",
                Price = 500,
                StockQuantity = 20
            });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CheckoutAsync_ValidRequest_CreatesOrder()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 1,
            DeliveryAddress = "Madurai Main Road",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>
            {
                new() { ProductId = 1, Quantity = 2 },
                new() { ProductId = 2, Quantity = 1 }
            }
        };

        var result = await service.CheckoutAsync(request);

        Assert.True(result.OrderId > 0);
        Assert.Equal(100500, result.TotalAmount);
        Assert.Equal("Pending", result.OrderStatus);
        Assert.Equal("Success", result.PaymentStatus);
        Assert.Equal(2, result.Items.Count);
    }

    [Fact]
    public async Task CheckoutAsync_ValidRequest_ReducesStock()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 1,
            DeliveryAddress = "Madurai",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>
            {
                new() { ProductId = 1, Quantity = 3 }
            }
        };

        await service.CheckoutAsync(request);

        var product = await context.Products.FindAsync(1);

        Assert.Equal(7, product!.StockQuantity);
    }

    [Fact]
    public async Task CheckoutAsync_EmptyCart_ThrowsException()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 1,
            DeliveryAddress = "Madurai",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>()
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(request));
    }

    [Fact]
    public async Task CheckoutAsync_InvalidUser_ThrowsException()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 99,
            DeliveryAddress = "Madurai",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>
            {
                new() { ProductId = 1, Quantity = 1 }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(request));
    }

    [Fact]
    public async Task CheckoutAsync_InsufficientStock_ThrowsException()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 1,
            DeliveryAddress = "Madurai",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>
            {
                new() { ProductId = 1, Quantity = 100 }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(request));
    }

    [Fact]
    public async Task CheckoutAsync_InvalidProduct_ThrowsException()
    {
        using var context = CreateContext();
        await SeedData(context);

        var service = new OrderService(context);

        var request = new CheckoutRequestDto
        {
            UserId = 1,
            DeliveryAddress = "Madurai",
            PaymentMethod = "UPI",
            Items = new List<CheckoutItemDto>
            {
                new() { ProductId = 999, Quantity = 1 }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(request));
    }

    [Fact]
    public async Task GetUserOrdersAsync_ExistingUser_ReturnsOrders()
    {
        using var context = CreateContext();
        await SeedData(context);

        context.Orders.Add(new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 50000,
            OrderStatus = "Pending",
            DeliveryAddress = "Madurai",
            OrderItems = new List<OrderItem>
        {
            new()
            {
                ProductId = 1,
                Quantity = 1,
                UnitPrice = 50000
            }
        }
        });

        await context.SaveChangesAsync();

        var service = new OrderService(context);

        var result = await service.GetUserOrdersAsync(1);

        Assert.Single(result);
        Assert.Equal(50000, result[0].TotalAmount);
    }

    [Fact]
    public async Task GetOrderByIdAsync_DifferentUser_ReturnsNull()
    {
        using var context = CreateContext();
        await SeedData(context);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 50000,
            OrderStatus = "Pending",
            DeliveryAddress = "Madurai"
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context);

        var result = await service.GetOrderByIdAsync(
            order.OrderId, 99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CancelOrderAsync_PendingOrder_RestoresStock()
    {
        using var context = CreateContext();
        await SeedData(context);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 50000,
            OrderStatus = "Pending",
            DeliveryAddress = "Madurai",
            OrderItems = new List<OrderItem>
        {
            new()
            {
                ProductId = 1,
                Quantity = 2,
                UnitPrice = 50000
            }
        }
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context);

        var result = await service.CancelOrderAsync(
            order.OrderId, 1);

        var product = await context.Products.FindAsync(1);

        Assert.True(result);
        Assert.Equal(12, product!.StockQuantity);
        Assert.Equal("Cancelled", order.OrderStatus);
    }

    [Fact]
    public async Task CancelOrderAsync_ShippedOrder_ThrowsException()
    {
        using var context = CreateContext();
        await SeedData(context);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 50000,
            OrderStatus = "Shipped",
            DeliveryAddress = "Madurai"
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CancelOrderAsync(order.OrderId, 1));
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_PendingToConfirmed_UpdatesStatus()
    {
        using var context = CreateContext();
        await SeedData(context);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 50000,
            OrderStatus = "Pending",
            DeliveryAddress = "Madurai"
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var service = new OrderService(context);

        var result = await service.UpdateOrderStatusAsync(
            order.OrderId, "Confirmed");

        Assert.True(result);
        Assert.Equal("Confirmed", order.OrderStatus);
    }
}
