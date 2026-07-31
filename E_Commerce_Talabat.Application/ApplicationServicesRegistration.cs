using E_Commerce_Talabat.Application.Contracts;
using E_Commerce_Talabat.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce_Talabat.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(ApplicationServicesRegistration).Assembly);
            services.AddScoped<IProductSevice, ProductService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddSingleton<ICacheService, CacheService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IOrderService, OrderService>();


            return services;
        }
    }
}
