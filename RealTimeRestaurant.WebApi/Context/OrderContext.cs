using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Entities;

namespace RealTimeRestaurant.WebApi.Context
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
