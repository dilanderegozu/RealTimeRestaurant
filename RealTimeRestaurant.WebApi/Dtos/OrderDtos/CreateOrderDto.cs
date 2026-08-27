namespace RealTimeRestaurant.WebApi.Dtos.OrderDtos
{
    public class CreateOrderDto
    {
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string TableNumber { get; set; }
        public string OrderStatus { get; set; }
        public DateTime OrderTime { get; set; }
    }
}
