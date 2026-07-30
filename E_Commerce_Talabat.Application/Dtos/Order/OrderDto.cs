using E_Commerce_Talabat.Application.Dtos.Identity;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Talabat.Application.Dtos.Order
{
    public class OrderDto
    {
        [Required(ErrorMessage = "BasketId is required")]
        public string BasketId { get; set; } = default!;
        [Required(ErrorMessage = "DeliveryMethod is required")]
        public int DeliveryMethod { get; set; }
        [Required(ErrorMessage = "ShipToAddress is required")]
        public AddressDto ShipToAddress { get; set; } = default!;
    }
}
