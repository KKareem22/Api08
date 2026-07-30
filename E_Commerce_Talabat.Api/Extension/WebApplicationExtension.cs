using E_Commerce_Talabat.Domain.Contracts;

namespace E_Commerce_Talabat.API.Extension
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seed = scope.ServiceProvider.GetKeyedService<IDataSeeder>("Catalog");
            var IdentitySeed = scope.ServiceProvider.GetKeyedService<IDataSeeder>("Identity");
            await seed.SeedDataAsync();
            await IdentitySeed.SeedDataAsync();
            return app;
        }
    }
}
