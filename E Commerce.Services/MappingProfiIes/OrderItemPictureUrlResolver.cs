using AutoMapper;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Services.MappingProfiIes
{

    public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        private readonly IConfiguration _configuration;

        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(OrderItem source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(value: source.Product.PictureUrl))
                return string.Empty;

            if (source.Product.PictureUrl.StartsWith(value: "http"))
                return source.Product.PictureUrl;

            var baseUrl = _configuration["URLs:BaseUrl"];
            if (string.IsNullOrEmpty(value: baseUrl))
                return string.Empty;

            return $"{baseUrl}{source.Product.PictureUrl}";
        }
    }
}
