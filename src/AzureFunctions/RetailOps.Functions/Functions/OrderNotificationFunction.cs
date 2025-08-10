using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace RetailOps.Functions.Functions
{
    public class OrderNotificationFunction
    {
        private readonly ILogger<OrderNotificationFunction> _logger;

        public OrderNotificationFunction(ILogger<OrderNotificationFunction> logger)
        {
            _logger = logger;
        }

        [Function("OrderNotification")]
        public void Run(  // Changed from async Task to void
            [ServiceBusTrigger("order-notifications", Connection = "ServiceBusConnection")] 
            string message)
        {
            _logger.LogInformation($"Order notification received: {message}");

            try
            {
                // Parse the order notification
                var orderNotification = JsonSerializer.Deserialize<dynamic>(message);
                
                _logger.LogInformation($"Processing notification for order: {orderNotification}");
                
                // Here you would typically:
                // - Send email confirmation to customer
                // - Update order status
                // - Trigger fulfillment process
                
                _logger.LogInformation("Order notification processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order notification");
                throw;
            }
        }
    }
}