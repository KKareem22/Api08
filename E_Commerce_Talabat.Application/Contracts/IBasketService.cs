using E_Commerce_Talabat.Application.Common;
using E_Commerce_Talabat.Application.Dtos.Baskets;

namespace E_Commerce_Talabat.Application.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketByIdAsync(string Id, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TLV = default, CancellationToken ct = default);
        Task<Result<bool>> DeleteBasketAsync(string Id, CancellationToken ct);
    }
}
