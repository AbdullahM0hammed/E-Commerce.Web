using AutoMapper;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOs.OrderDTOs;

namespace E_Commerce.Services.MappingProfiIes
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDTO, OrderAddress>().ReverseMap();

            CreateMap<AddressDTO, Address>().ReverseMap();

            CreateMap<DeliveryMethod, DeliveryMethodDTO>().ForMember(D => D.Cost, O => O.MapFrom(S => S.Price));

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(D => D.ProductName,
                    O => O.MapFrom(S => S.Product.ProductName))
                .ForMember(D => D.PictureUrl,
                    O => O.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(D => D.Items,
                    O => O.MapFrom(S => S.OrderItems))
                .ForMember(D => D.DeliveryMethod,
                    O => O.MapFrom(S => S.DeliveryMethod.ShortName))
                .ForMember(D => D.OrderStatus,
                    O => O.MapFrom(S => S.OrderStatus.ToString()))
                .ForMember(D => D.Total,
                    O => O.MapFrom(S => S.SubTotal + S.DeliveryMethod.Price));
        }
    }
}