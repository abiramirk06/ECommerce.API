
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs.Orders;

public class CheckoutRequestDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    [StringLength(300, MinimumLength = 5)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public List<CheckoutItemDto> Items { get; set; } = new();
}
