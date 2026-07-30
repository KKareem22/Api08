using E_Commerce_Talabat.Application.Contracts;
using E_Commerce_Talabat.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce_Talabat.Application.Services
{
    internal class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepository;

        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public async Task<string?> GetDataAsync(string cacheKey)
        =>await _cacheRepository.GetAsync(cacheKey);

        public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var JsonValue = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await _cacheRepository.SetAsync(cacheKey, JsonValue, timeToLive, ct);
        }
    }
}
