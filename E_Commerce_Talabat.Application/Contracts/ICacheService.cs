namespace E_Commerce_Talabat.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cacheKey);
        Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? timeToLive = default, CancellationToken ct = default);
    }
}
