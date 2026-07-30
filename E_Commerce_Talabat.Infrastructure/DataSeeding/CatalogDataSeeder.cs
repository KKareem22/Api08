using E_Commerce_Talabat.Domain.Common;
using E_Commerce_Talabat.Domain.Contracts;
using E_Commerce_Talabat.Domain.Entites.Orders;
using E_Commerce_Talabat.Domain.Entites.Products;
using E_Commerce_Talabat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_Commerce_Talabat.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);
                //Seeding
                //C:\Users\Dell\source\repos\E_Commerce\E_Commerce.API\bin\Debug\net8.0\DataSeed
                var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmpty<ProductBrand, int>(rootPath, "brands.json", ct);
                await SeedIfEmpty<ProductType, int>(rootPath, "types.json", ct);
                await SeedIfEmpty<Product, int>(rootPath, "products.json", ct);
                await SeedIfEmpty<DeliveryMethod, int>(rootPath, "delivery.json", ct);
                int result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation($"{result} added .");
                else
                    logger.LogInformation("DataBase Already Seeded .");
            }
            catch
            {

            }
        }


        private async Task SeedIfEmpty<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Table Already Has Data .");
                return;
            }
            var FilePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(FilePath))
            {
                logger.LogWarning($"File {fileName} is not Found .");
                return;
            }
            using var fileStream = File.OpenRead(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options, ct);
            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);
        }

    }
}
