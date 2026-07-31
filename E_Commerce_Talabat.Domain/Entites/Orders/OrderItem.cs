using E_Commerce_Talabat.Domain.Common;

namespace E_Commerce_Talabat.Domain.Entites.Orders
{
    public class OrderItem : BaseEntity<int>
    {

        public ProductItemOrdered Product { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
