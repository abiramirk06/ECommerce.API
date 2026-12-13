using ECommerce.API.Data;
using ECommerce.API.DTOs.Inventory;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryResponseDto>> GetAllInventoryAsync()
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .ToListAsync();

        return inventory.Select(MapToDto).ToList();
    }

    public async Task<InventoryResponseDto?> GetInventoryByProductIdAsync(
        int productId)
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        return inventory == null ? null : MapToDto(inventory);
    }

    public async Task<InventoryResponseDto?> UpdateInventoryAsync(
        int productId,
        UpdateInventoryDto request)
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        if (inventory == null)
            return null;

        inventory.AvailableStock = request.AvailableStock;
        inventory.ReorderLevel = request.ReorderLevel;
        inventory.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(inventory);
    }

    public async Task<List<InventoryResponseDto>> GetLowStockAsync()
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .Where(i => i.AvailableStock > 0 &&
                        i.AvailableStock <= i.ReorderLevel)
            .ToListAsync();

        return inventory.Select(MapToDto).ToList();
    }

    public async Task<List<InventoryResponseDto>> GetOutOfStockAsync()
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .Where(i => i.AvailableStock == 0)
            .ToListAsync();

        return inventory.Select(MapToDto).ToList();
    }

    private static InventoryResponseDto MapToDto(Inventory inventory)
    {
        return new InventoryResponseDto
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product?.ProductName ?? string.Empty,
            AvailableStock = inventory.AvailableStock,
            ReorderLevel = inventory.ReorderLevel,
            LastUpdated = inventory.LastUpdated,
            IsLowStock = inventory.AvailableStock > 0 &&
                         inventory.AvailableStock <= inventory.ReorderLevel,
            IsOutOfStock = inventory.AvailableStock == 0
        };
    }
}