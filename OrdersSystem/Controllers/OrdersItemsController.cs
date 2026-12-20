using Microsoft.AspNetCore.Mvc;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;

namespace OrdersSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersItemsController : ControllerBase
    {
        private readonly IOrdersItemsService _ordersItemsService;
        private readonly ILogger<OrdersItemsController> _logger;

        public OrdersItemsController(IOrdersItemsService ordersItemsService, ILogger<OrdersItemsController> logger)
        {
            _ordersItemsService = ordersItemsService;
            _logger = logger;
        }


        [HttpGet("{itemID}")]
        public async Task<ActionResult<OrderItemResponse?>> GetOrderItemById(Guid itemID)
        {
            _logger.LogInformation($"Retrieving order item by Order Item ID: {itemID}...");

            var orderItem = await _ordersItemsService.GetOrderItemByOrderItemId(itemID);

            if (orderItem == null)
            {
                _logger.LogWarning($"Order item not found for Order Item ID: {itemID}.");
                return NotFound();
            }

            _logger.LogInformation($"Order item retrieved successfully. Order Item ID: {itemID}.");

            return Ok(orderItem);
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderItemResponse>>> GetOrderItemsByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Retrieving order items for Order ID: {orderId}...");

            var orderItems = await _ordersItemsService.GetOrderItemsByOrderId(orderId);

            _logger.LogInformation($"Order items retrieved successfully for Order ID: {orderId}.");

            return Ok(orderItems);
        }

        [HttpPost]
        public async Task<ActionResult<OrderItemResponse>> AddOrderItem(Guid orderId, OrderItemAddRequest orderItemRequest)
        {
            _logger.LogInformation($"Adding order item for Order ID: {orderId}...");

            var addedOrderItem = await _ordersItemsService.AddOrderItem(orderId, orderItemRequest);

            if (addedOrderItem == null)
            {
                return NotFound("Order not found.");
            }

            _logger.LogInformation($"Order item added successfully. Order Item ID: {addedOrderItem.OrderItemId}.");

            return CreatedAtAction(nameof(GetOrderItemById), new { itemID = addedOrderItem.OrderItemId }, addedOrderItem);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderItemResponse>> UpdateOrderItem(Guid id, OrderItemUpdateRequest orderItemRequest)
        {
            if (id != orderItemRequest.OrderItemId)
            {
                _logger.LogWarning($"Invalid Order Item ID in the request: {orderItemRequest.OrderItemId}.");
                return BadRequest();
            }

            _logger.LogInformation($"Updating order item. Order Item ID: {id}...");

            var updatedOrderItem = await _ordersItemsService.UpdateOrderItem(orderItemRequest);

            if (updatedOrderItem == null)
            {
                return NotFound();
            }

            _logger.LogInformation($"Order item updated successfully. Order Item ID: {updatedOrderItem.OrderItemId}.");

            return Ok(updatedOrderItem);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrderItem(Guid orderId, Guid id)
        {
            _logger.LogInformation($"Deleting order item. Order Item ID: {id}...");

            var isDeleted = await _ordersItemsService.DeleteOrderItemByOrderItemId(orderId, id);

            if (!isDeleted)
            {
                _logger.LogWarning($"Order item not found for deletion. Order Item ID: {id}.");
                return NotFound();
            }

            _logger.LogInformation($"Order item deleted successfully. Order Item ID: {id}.");

            return NoContent();
        }


    }

    
}
