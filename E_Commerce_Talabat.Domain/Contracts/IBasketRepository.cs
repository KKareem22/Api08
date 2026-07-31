using E_Commerce_Talabat.Domain.Entites.Basket;

namespace E_Commerce_Talabat.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketByIdAsync(string Id, CancellationToken ct = default);
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeSpan = default, CancellationToken ct = default);
        Task<bool> DeleteBasketAsync(string Id, CancellationToken ct);
    }
}
