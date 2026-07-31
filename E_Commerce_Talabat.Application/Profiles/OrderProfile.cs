using AutoMapper;
using E_Commerce_Talabat.Application.Dtos.Identity;
using E_Commerce_Talabat.Application.Dtos.Order;
using E_Commerce_Talabat.Domain.Entites.Orders;

namespace E_Commerce_Talabat.Application.Profiles
{
    internal class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>().
                ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForMember(dest => dest.DeliveryMethodCost, opt => opt.MapFrom(src => src.DeliveryMethod.Cost));
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<OrderItemsPictureUrlResolver>())
                ;
            CreateMap<DeliveryMethod, DeliveryMethodDto>();
        }
    }
}
