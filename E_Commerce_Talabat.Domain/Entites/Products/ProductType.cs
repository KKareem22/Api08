using E_Commerce_Talabat.Domain.Common;

namespace E_Commerce_Talabat.Domain.Entites.Products
{
    public class ProductType : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
