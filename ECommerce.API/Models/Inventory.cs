using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    [Range(0, int.MaxValue)]
    public int AvailableStock { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; }

    public DateTime LastUpdated { get; set; }

    // Navigation property
    public Product? Product { get; set; }
}