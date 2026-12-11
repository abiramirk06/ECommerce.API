
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs.Orders;

public class UpdateOrderStatusDto
{
    [Required]
    public string OrderStatus { get; set; } = string.Empty;
}
