using Microsoft.EntityFrameworkCore;
using RetailOps.Functions.Models;

namespace RetailOps.Functions.Data
{
    public class RetailOpsContext : DbContext
    {
        public RetailOpsContext(DbContextOptions<RetailOpsContext> options) : base(options) { }
        
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}