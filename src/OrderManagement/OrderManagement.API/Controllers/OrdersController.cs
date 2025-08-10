using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(OrderContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            _logger.LogInformation("Getting all orders");
            return await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            _logger.LogInformation($"Getting order with ID: {id}");
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
            
            if (order == null)
                return NotFound();
                
            return order;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(CreateOrderRequest request)
        {
            _logger.LogInformation($"Creating new order for customer: {request.CustomerId}");

            var order = new Order
            {
                CustomerId = request.CustomerId,
                Status = OrderStatus.Pending,
                Items = request.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = $"Product {item.ProductId}", // In real app, you'd lookup from Product Catalog
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            order.TotalAmount = order.Items.Sum(item => item.TotalPrice);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order {order.Id} created successfully");
            
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatus newStatus)
        {
            _logger.LogInformation($"Updating order {id} status to {newStatus}");

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            var oldStatus = order.Status;
            order.Status = newStatus;
            
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order {id} status changed from {oldStatus} to {newStatus}");

            return Ok(new { OrderId = id, OldStatus = oldStatus, NewStatus = newStatus });
        }
    }
}