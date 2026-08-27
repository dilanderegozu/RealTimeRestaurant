using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeRestaurant.WebApi.Context;
using RealTimeRestaurant.WebApi.Dtos.OrderDtos;
using RealTimeRestaurant.WebApi.Services.OrderService;

namespace RealTimeRestaurant.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto)
        {
            await _orderService.CreateOrderAsync(createOrderDto);
            return Ok("Ekleme Başarılı");
        }
    }
}
