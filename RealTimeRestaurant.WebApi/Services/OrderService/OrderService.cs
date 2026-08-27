using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Context;
using RealTimeRestaurant.WebApi.Dtos.OrderDtos;
using RealTimeRestaurant.WebApi.Entities;
using RealTimeRestaurant.WebApi.Hubs;

namespace RealTimeRestaurant.WebApi.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly OrderContext _context;
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderService(OrderContext context, IHubContext<OrderHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<List<ResultOrderDto>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .OrderByDescending(x => x.OrderTime)
                .Select(x => new ResultOrderDto
                {
                    OrderId = x.OrderId,
                    ProductName = x.ProductName,
                    ProductPrice = x.ProductPrice,
                    TableNumber = x.TableNumber,
                    OrderStatus = x.OrderStatus,
                    OrderTime = x.OrderTime
                })
                .ToListAsync();
        }

        public async Task<GetOrderByIdDto?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(x => x.OrderId == id)
                .Select(x => new GetOrderByIdDto
                {
                    OrderId = x.OrderId,
                    ProductName = x.ProductName,
                    ProductPrice = x.ProductPrice,
                    TableNumber = x.TableNumber,
                    OrderStatus = x.OrderStatus,
                    OrderTime = x.OrderTime
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            var order = new Order
            {
                ProductName = createOrderDto.ProductName,
                ProductPrice = createOrderDto.ProductPrice,
                TableNumber = createOrderDto.TableNumber,
                OrderStatus = "Pending",
                OrderTime = DateTime.UtcNow
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            var totelOrderCount = await _context.Orders.CountAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveTotalOrderCount", totelOrderCount);
        
        }

        public async Task UpdateOrderAsync(UpdateOrderDto updateOrderDto)
        {
            var order = await _context.Orders.FindAsync(updateOrderDto.OrderId);

            if (order == null)
                throw new KeyNotFoundException("Sipariş bulunamadı.");

            order.ProductName = updateOrderDto.ProductName;
            order.ProductPrice = updateOrderDto.ProductPrice;
            order.TableNumber = updateOrderDto.TableNumber;
            order.OrderStatus = updateOrderDto.OrderStatus;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                throw new KeyNotFoundException("Sipariş bulunamadı.");

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
        }
    }
}