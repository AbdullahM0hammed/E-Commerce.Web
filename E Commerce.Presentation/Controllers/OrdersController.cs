using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers
{
    [Authorize]
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // POST: BaseUrl/api/Orders
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDTO>> CreateOrder([FromBody] OrderDTO orderDTO)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email)!;

            var Result = await _orderService.CreateOrderAsync(
                orderDTO: orderDTO,
                Email: Email);

            return HandleResult(result: Result);
        }

        // GET: BaseUrl/api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDTO>>> GetOrdersByEmail()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email)!;

            var Orders = await _orderService.GetOrdersByEmailAsync(
                userEmail: Email);

            return Ok(value: Orders);
        }

        // GET: BaseUrl/api/Orders/deliveryMethods
        [HttpGet(template: "deliveryMethods")]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDTO>>> GetDeliveryMethods()
        {
            var DeliveryMethods = await _orderService.GetDeliveryMethodsAsync();

            return Ok(value: DeliveryMethods);
        }

        // GET: BaseUrl/api/Orders/{id}
        [HttpGet(template: "{id:guid}")]
        public async Task<ActionResult<OrderToReturnDTO>> GetOrderById(Guid id)
        {
            var Result = await _orderService.GetOrderByIdAsync(id: id);

            return HandleResult(result: Result);
        }
    }
}