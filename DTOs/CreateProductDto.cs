
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs;

public class CreateProductDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
