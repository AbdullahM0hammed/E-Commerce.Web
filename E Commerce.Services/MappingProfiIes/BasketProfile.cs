using AutoMapper;
using E_Commerce.Domain.Entities.Basket_Module;
using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiIes
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDTO>().ReverseMap();
            CreateMap<BasketItem, BasketItemDTO>().ReverseMap();
            /*
             * Riok.Mapperly
                 [Mapper]
    public partial class BasketMapper
    {
        public partial BasketDTO ToDTO(CustomerBasket basket);
        public partial CustomerBasket ToEntity(BasketDTO dto);

        public partial BasketItemDTO ItemToDTO(BasketItem item);
        public partial BasketItem ItemToEntity(BasketItemDTO dto);
    }
             */
        }
    }
}
