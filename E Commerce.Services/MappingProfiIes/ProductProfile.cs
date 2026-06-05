using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.MappingProfiIes;
using E_Commerce.Services.MappingProfiles;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDTO>();

            CreateMap<ProductType, TypeDTO>();

            CreateMap<Product, ProductDTO>()
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<ProductPictureUrlResolver>());
        }
    }
}