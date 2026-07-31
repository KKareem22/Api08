namespace E_Commerce_Talabat.Application.Dtos.Baskets
{
    public class BasketDto
    {
        public string Id { get; set; }
        public ICollection<BasketItemDto> BasketItems { get; set; }
        public string? ClientSecert { get; set; }
        public string? PaymentIntentId { get; set; }
        public int? DeliveryMethodId { get; set; }
        public decimal? ShippingPrice { get; set; }
    }
}
