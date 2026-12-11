
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Category name is required")]
    [StringLength(50, MinimumLength = 3)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}
