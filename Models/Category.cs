
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    // Navigation property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
