using E_Commerce.Shared.Common;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction
{
    public interface IOrderService
    {
        Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string Email);

        Task<IEnumerable<DeliveryMethodDTO>> GetDeliveryMethodsAsync();

        Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(Guid id);

        Task<IEnumerable<OrderToReturnDTO>> GetOrdersByEmailAsync(string userEmail);
    }
}
