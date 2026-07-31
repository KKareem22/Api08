using E_Commerce_Talabat.Domain.Entites.Orders;

namespace E_Commerce_Talabat.Application.Specifications
{
    internal class OrderSpecification : BaseSpecification<Order, Guid>
    {
        public OrderSpecification(string email) : base(x => x.BuyerEmail == email)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
            AddOrderByDesc(x => x.OrderDate);
        }
        public OrderSpecification(Guid id,string email) : base(x => x.BuyerEmail == email&&x.Id==id)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
        }
    }
}
