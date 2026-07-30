using E_Commerce_Talabat.Domain.Common;

namespace E_Commerce_Talabat.Domain.Entites.Orders
{
    public class Order : BaseEntity<Guid>
    {
        private Order()
        {

        }
        public Order(string buyerEmail, OrderAddress shippingAddress, ICollection<OrderItem> items, DeliveryMethod deliveryMethod, decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            Items = items;
            DeliveryMethod = deliveryMethod;
            SubTotal = subTotal;
        }

        public string BuyerEmail { get; set; } = default!;
        public OrderAddress ShippingAddress { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; }//Fk
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost ?? 0);


    }
}
