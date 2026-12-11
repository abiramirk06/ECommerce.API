
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.DTOs.Orders;

public class CheckoutItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}
