using Microsoft.EntityFrameworkCore;
using ProductCatalog.API.Models;

namespace ProductCatalog.API.Data
{
    public class ProductContext : DbContext
    {
        public ProductContext(DbContextOptions<ProductContext> options) : base(options) { }
        
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed some sample data
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Gaming Laptop", Price = 999.99m, StockQuantity = 10, Category = "Electronics" },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless Mouse", Price = 29.99m, StockQuantity = 50, Category = "Electronics" },
                new Product { Id = 3, Name = "Book", Description = "Programming Book", Price = 39.99m, StockQuantity = 25, Category = "Books" }
            );
        }
    }
}