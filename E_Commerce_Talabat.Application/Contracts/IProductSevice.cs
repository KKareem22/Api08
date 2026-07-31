using E_Commerce_Talabat.Application.Common;
using E_Commerce_Talabat.Application.Dtos.Products;

namespace E_Commerce_Talabat.Application.Contracts
{
    public interface IProductSevice
    {
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
