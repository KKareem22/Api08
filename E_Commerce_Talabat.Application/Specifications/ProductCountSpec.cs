using E_Commerce_Talabat.Application.Common;
using E_Commerce_Talabat.Domain.Entites.Products;

namespace E_Commerce_Talabat.Application.Specifications
{
    internal class ProductCountSpec : BaseSpecification<Product, int>
    {
        public ProductCountSpec(ProductQueryParams queryParams) : base(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value)
            && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {

        }
    }
}
