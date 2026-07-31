using E_Commerce_Talabat.Domain.Entites.Products;

namespace E_Commerce_Talabat.Application.Specifications
{
    internal class ProductWithIdSpecification : BaseSpecification<Product, int>
    {
        public ProductWithIdSpecification(HashSet<int> ProductIds) : base(p => ProductIds.Contains(p.Id))
        {
            
        }
    }
}
