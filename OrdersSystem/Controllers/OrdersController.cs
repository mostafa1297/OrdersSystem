using Microsoft.AspNetCore.Mvc;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;

namespace OrdersSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrdersService ordersService, ILogger<OrdersController> logger)
        {
            _ordersService = ordersService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponse>> GetOrderById(Guid id)
        {
            _logger.LogInformation($"Retrieving order with ID: {id}");

            var order = await _ordersService.GetOrderByOrderId(id);

            if (order == null)
            {
                _logger.LogWarning($"Order with ID {id} not found");
                return NotFound();
            }

            _logger.LogInformation($"Order with ID {id} retrieved successfully");

            return Ok(order);
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderResponse>>> GetAllOrders()
        {
            _logger.LogInformation("Retrieving all orders");

            var orders = await _ordersService.GetAllOrders();

            _logger.LogInformation("All orders retrieved successfully");

            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> AddOrder(OrderAddRequest orderRequest)
        {
            _logger.LogInformation("Adding a new order");

            var addedOrder = await _ordersService.AddOrder(orderRequest);

            _logger.LogInformation($"Order with ID {addedOrder.OrderId} added successfully");

            return CreatedAtAction(nameof(GetOrderById), new { id = addedOrder.OrderId }, addedOrder);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderResponse>> UpdateOrder(Guid id, OrderUpdateRequest orderRequest)
        {
            if (id != orderRequest.OrderId)
            {
                _logger.LogWarning($"Mismatched ID between route parameter ({id}) and order request ({orderRequest.OrderId})");
                return BadRequest();
            }

            _logger.LogInformation($"Updating order with ID: {id}");

            var updatedOrder = await _ordersService.UpdateOrder(orderRequest);

            if (updatedOrder == null)
                return NotFound();

            _logger.LogInformation($"Order with ID {id} updated successfully");

            return Ok(updatedOrder);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrder(Guid id)
        {
            _logger.LogInformation($"Deleting order with ID: {id}");

            var isDeleted = await _ordersService.DeleteOrderByOrderId(id);

            if (!isDeleted)
            {
                _logger.LogWarning($"Order with ID {id} not found");
                return NotFound();
            }

            _logger.LogInformation($"Order with ID {id} deleted successfully");

            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<OrderResponse>>> GetFilteredOrders(
        string searchBy, string? searchString)
        {
            _logger.LogInformation("Retrieving filtered orders");

            var orders = await _ordersService.GetFilteredOrders(searchBy, searchString);

            _logger.LogInformation("Filtered orders retrieved successfully");

            return Ok(orders);
        }
    }
}
