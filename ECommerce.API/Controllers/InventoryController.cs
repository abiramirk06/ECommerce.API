using ECommerce.API.DTOs.Inventory;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllInventory()
    {
        var inventory = await _inventoryService.GetAllInventoryAsync();
        return Ok(inventory);
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var inventory =
            await _inventoryService.GetInventoryByProductIdAsync(productId);

        if (inventory == null)
            return NotFound(new { message = "Inventory not found." });

        return Ok(inventory);
    }

    [HttpPut("product/{productId:int}")]
    public async Task<IActionResult> UpdateInventory(
        int productId,
        UpdateInventoryDto request)
    {
        var inventory =
            await _inventoryService.UpdateInventoryAsync(productId, request);

        if (inventory == null)
            return NotFound(new { message = "Inventory not found." });

        return Ok(inventory);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var inventory = await _inventoryService.GetLowStockAsync();
        return Ok(inventory);
    }

    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStock()
    {
        var inventory = await _inventoryService.GetOutOfStockAsync();
        return Ok(inventory);
    }
}