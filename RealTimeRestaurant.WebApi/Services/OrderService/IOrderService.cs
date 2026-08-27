using RealTimeRestaurant.WebApi.Dtos.OrderDtos;

namespace RealTimeRestaurant.WebApi.Services.OrderService
{
    public interface IOrderService
    {
        Task<List<ResultOrderDto>> GetAllOrdersAsync();
        Task<GetOrderByIdDto> GetOrderByIdAsync(int id);
        Task CreateOrderAsync(CreateOrderDto createOrderDto);
        Task UpdateOrderAsync(UpdateOrderDto updateOrderDto);
        Task DeleteOrderAsync(int id);
    }
}
