using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Context;

namespace RealTimeRestaurant.WebApi.Hubs
{
    public class OrderHub:Hub 
    {
        private readonly OrderContext _context;

        public OrderHub(OrderContext context)
        {
            _context = context;
        }
        public async Task GetTotalOrderCount()
        {
            var count = await _context.Orders.CountAsync();
            await Clients.All.SendAsync("ReceiveTotalOrderCount", count);

         
        }

        public async Task GetPreparingOrderCount()
        {
            var preparingOrderCount = await _context.Orders.Where(x => x.OrderStatus == "Hazırlanıyor").CountAsync();
            await Clients.All.SendAsync("ReceivePreparingOrderCount", preparingOrderCount);
        }
    }
}
