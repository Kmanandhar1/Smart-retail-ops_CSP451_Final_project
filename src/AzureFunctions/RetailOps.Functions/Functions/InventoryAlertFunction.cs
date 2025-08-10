using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RetailOps.Functions.Data;
using RetailOps.Functions.Models;

namespace RetailOps.Functions.Functions
{
    public class InventoryAlertFunction
    {
        private readonly ILogger<InventoryAlertFunction> _logger;
        private readonly RetailOpsContext _context;

        public InventoryAlertFunction(ILogger<InventoryAlertFunction> logger, RetailOpsContext context)
        {
            _logger = logger;
            _context = context;
        }

        [Function("InventoryAlert")]
        public async Task Run([TimerTrigger("0 */30 * * * *")] TimerInfo timer) // Runs every 30 minutes
        {
            _logger.LogInformation($"Inventory Alert function executed at: {DateTime.Now}");

            try
            {
                // Find products with low stock (less than 5)
                var lowStockProducts = await _context.Products
                    .Where(p => p.StockQuantity < 5)
                    .ToListAsync();

                if (lowStockProducts.Any())
                {
                    _logger.LogWarning($"Found {lowStockProducts.Count} products with low stock:");
                    
                    foreach (var product in lowStockProducts)
                    {
                        _logger.LogWarning($"LOW STOCK ALERT: {product.Name} - Only {product.StockQuantity} remaining");
                        
                        // Here you could send emails, Teams notifications, etc.
                        // For now, we'll just log the alerts
                    }
                }
                else
                {
                    _logger.LogInformation("All products have sufficient stock levels");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking inventory levels");
            }
        }
    }
}