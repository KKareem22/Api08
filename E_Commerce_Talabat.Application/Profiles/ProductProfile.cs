using AutoMapper;
using E_Commerce_Talabat.Application.Dtos.Products;
using E_Commerce_Talabat.Domain.Entites.Products;

namespace E_Commerce_Talabat.Application.Profiles
{
    internal class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand,BrandDto>();
            CreateMap<ProductType,TypeDto>();
            CreateMap<Product,ProductDto>()
                .ForMember(dest=>dest.ProductBrand,opt=>opt.MapFrom(src=>src.Brand.Name))
                .ForMember(dest=>dest.ProductType,opt=>opt.MapFrom(src=>src.Type.Name))
                .ForMember(dest=>dest.PictureUrl,opt=>opt.MapFrom<PictureUrlResolver>());
        }
    }
}
