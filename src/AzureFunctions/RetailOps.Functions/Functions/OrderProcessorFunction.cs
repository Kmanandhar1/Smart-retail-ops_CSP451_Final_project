using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RetailOps.Functions.Data;
using RetailOps.Functions.Models;
using System.Net;
using System.Text.Json;

namespace RetailOps.Functions.Functions
{
    public class OrderProcessorFunction
    {
        private readonly ILogger<OrderProcessorFunction> _logger;
        private readonly RetailOpsContext _context;

        public OrderProcessorFunction(ILogger<OrderProcessorFunction> logger, RetailOpsContext context)
        {
            _logger = logger;
            _context = context;
        }

        [Function("ProcessOrder")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Processing new order request");

            try
            {
                // Read the request body
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var order = JsonSerializer.Deserialize<Order>(requestBody, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });

                if (order == null)
                {
                    return await CreateResponse(req, HttpStatusCode.BadRequest, "Invalid order data");
                }

                // Validate stock levels
                foreach (var item in order.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return await CreateResponse(req, HttpStatusCode.BadRequest, $"Product {item.ProductId} not found");
                    }
                    
                    if (product.StockQuantity < item.Quantity)
                    {
                        return await CreateResponse(req, HttpStatusCode.BadRequest, 
                            $"Insufficient stock for {product.Name}. Available: {product.StockQuantity}, Requested: {item.Quantity}");
                    }
                }

                // Process the order
                order.Status = "Processing";
                _context.Orders.Add(order);

                // Update stock levels
                foreach (var item in order.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        _logger.LogInformation($"Updated stock for {product.Name}: {product.StockQuantity} remaining");
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Order {order.Id} processed successfully");
                
                return await CreateResponse(req, HttpStatusCode.OK, new { 
                    message = "Order processed successfully", 
                    orderId = order.Id,
                    status = order.Status 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order");
                return await CreateResponse(req, HttpStatusCode.InternalServerError, "Error processing order");
            }
        }

        private async Task<HttpResponseData> CreateResponse(HttpRequestData req, HttpStatusCode statusCode, object data)
        {
            var response = req.CreateResponse(statusCode);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonSerializer.Serialize(data));
            return response;
        }
    }
}