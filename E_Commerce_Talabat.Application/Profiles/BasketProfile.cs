using AutoMapper;
using E_Commerce_Talabat.Application.Dtos.Baskets;
using E_Commerce_Talabat.Domain.Entites.Basket;

namespace E_Commerce_Talabat.Application.Profiles
{
    internal class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}
