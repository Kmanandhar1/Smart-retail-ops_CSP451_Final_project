using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Models;

namespace OrderManagement.API.Data
{
    public class OrderContext : DbContext
    {
        public OrderContext(DbContextOptions<OrderContext> options) : base(options) { }
        
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure decimal precision
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            // Configure relationships
            modelBuilder.Entity<OrderItem>()
                .HasOne<Order>()
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);

            // Seed sample data
            var sampleOrder = new Order 
            { 
                Id = 1, 
                CustomerId = "CUST001", 
                Status = OrderStatus.Pending,
                TotalAmount = 1069.97m,
                OrderDate = DateTime.UtcNow.AddHours(-2)
            };

            var sampleItems = new List<OrderItem>
            {
                new OrderItem { Id = 1, OrderId = 1, ProductId = 1, ProductName = "Laptop", Quantity = 1, UnitPrice = 999.99m },
                new OrderItem { Id = 2, OrderId = 1, ProductId = 2, ProductName = "Mouse", Quantity = 2, UnitPrice = 29.99m }
            };

            modelBuilder.Entity<Order>().HasData(sampleOrder);
            modelBuilder.Entity<OrderItem>().HasData(sampleItems);
        }
    }
}