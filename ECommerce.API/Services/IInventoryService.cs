using ECommerce.API.DTOs.Inventory;

namespace ECommerce.API.Services;

public interface IInventoryService
{
    Task<List<InventoryResponseDto>> GetAllInventoryAsync();

    Task<InventoryResponseDto?> GetInventoryByProductIdAsync(int productId);

    Task<InventoryResponseDto?> UpdateInventoryAsync(
        int productId,
        UpdateInventoryDto request);

    Task<List<InventoryResponseDto>> GetLowStockAsync();

    Task<List<InventoryResponseDto>> GetOutOfStockAsync();
}