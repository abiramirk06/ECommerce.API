using ECommerce.API.Data;
using ECommerce.API.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardResponseDto> GetDashboardSummaryAsync()
    {
        var totalProducts = await _context.Products.CountAsync();

        var totalCategories = await _context.Categories.CountAsync();

        var totalCustomers = await _context.Users
            .CountAsync(u => u.Role == "Customer");

        var totalOrders = await _context.Orders.CountAsync();

        var totalRevenue = await _context.Orders
            .Where(o => o.OrderStatus != "Cancelled")
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        var pendingOrders = await _context.Orders
            .CountAsync(o => o.OrderStatus == "Pending");

        var lowStockProducts = await _context.Inventories
            .CountAsync(i =>
                i.AvailableStock > 0 &&
                i.AvailableStock <= i.ReorderLevel);

        var outOfStockProducts = await _context.Inventories
            .CountAsync(i => i.AvailableStock == 0);

        return new DashboardResponseDto
        {
            TotalProducts = totalProducts,
            TotalCategories = totalCategories,
            TotalCustomers = totalCustomers,
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            PendingOrders = pendingOrders,
            LowStockProducts = lowStockProducts,
            OutOfStockProducts = outOfStockProducts
        };
    }
}