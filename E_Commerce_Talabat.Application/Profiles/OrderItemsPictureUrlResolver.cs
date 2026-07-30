using AutoMapper;
using E_Commerce_Talabat.Application.Dtos.Order;
using E_Commerce_Talabat.Domain.Entites.Orders;
using Microsoft.Extensions.Options;

namespace E_Commerce_Talabat.Application.Profiles
{
    internal class OrderItemsPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly UrlSettings _urlSettings;
        public OrderItemsPictureUrlResolver(IOptions<UrlSettings> options)
        {
            _urlSettings = options.Value;

        }
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
            var path = source.Product.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";
        }
    }
}
