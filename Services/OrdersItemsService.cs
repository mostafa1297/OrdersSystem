using Microsoft.Extensions.Logging;
using RepositoryContracts.Interfaces;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;

namespace Services
{
    public class OrdersItemsService : IOrdersItemsService
    {
        private readonly IOrdersItemsRepository _ordersItemsRepository;
        private readonly IOrdersRepository _ordersRepository;
        private readonly ILogger<OrdersItemsService> _logger;
        public OrdersItemsService(IOrdersItemsRepository ordersItemsRepository, IOrdersRepository ordersRepository, ILogger<OrdersItemsService> logger)
        {
            _ordersItemsRepository = ordersItemsRepository;
            _ordersRepository = ordersRepository;
            _logger = logger;
        }

        public async Task<OrderItemResponse?> AddOrderItem(Guid orderId, OrderItemAddRequest orderItemAddRequest)
        {
            _logger.LogInformation("Adding order item...");

            var order = await _ordersRepository.GetOrderByOrderId(orderId);

            if (order == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found.", orderId);
                return null;
            }

            var orderItem = orderItemAddRequest.ToOrderItem();

            orderItem.OrderItemId = Guid.NewGuid();
            orderItem.OrderId = orderId;

            var addedOrderItem = await _ordersItemsRepository.AddOrderItem(orderItem);

            _logger.LogInformation($"Order item added successfully. Order Item ID: {addedOrderItem.OrderItemId}.");

            return addedOrderItem.ToOrderItemResponse();

        }

        public async Task<bool> DeleteOrderItemByOrderItemId(Guid orderId, Guid orderItemId)
        {
            _logger.LogInformation($"Deleting order item with ID: {orderItemId}...");

            var isDeleted = await _ordersItemsRepository.DeleteOrderItemByOrderItemId(orderId, orderItemId);

            if (isDeleted)
            {
                _logger.LogInformation($"Order item deleted successfully. ID: {orderItemId}.");
            }
            else
            {
                _logger.LogWarning($"Order item not found for deletion. ID: {orderItemId}.");
            }

            return isDeleted;
        }

        public async Task<List<OrderItemResponse>> GetAllOrderItems()
        {
            _logger.LogInformation("Retrieving all order items...");

            var ordersItems = await _ordersItemsRepository.GetAllOrderItems();

            _logger.LogInformation("All order items retrieved successfully.");

            return ordersItems.ToOrderItemResponseList();
        }

        public async Task<OrderItemResponse?> GetOrderItemByOrderItemId(Guid orderItemId)
        {
            _logger.LogInformation($"Retrieving order item by Order Item ID: {orderItemId}...");

            var orderItem = await _ordersItemsRepository.GetOrderItemByOrderItemId(orderItemId);

            if (orderItem == null)
                _logger.LogWarning($"Order item not found for Order Item ID: {orderItemId}.");

            else
                _logger.LogInformation($"Order item retrieved successfully. Order Item ID: {orderItemId}.");

            return orderItem?.ToOrderItemResponse();
        }

        public async Task<List<OrderItemResponse>> GetOrderItemsByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Retrieving order items for Order ID: {orderId}...");

            var orderItems = await _ordersItemsRepository.GetOrderItemsByOrderId(orderId);

            _logger.LogInformation($"Order items retrieved successfully for Order ID: {orderId}.");

            if (orderItems.Count == 0)
            {
                _logger.LogWarning($"No order found with ID: {orderId}, or the order contains no order items.");
                return new List<OrderItemResponse>();
            }

            return orderItems.ToOrderItemResponseList();
        }

        public async Task<OrderItemResponse?> UpdateOrderItem(OrderItemUpdateRequest orderItemUpdateRequest)
        {
            _logger.LogInformation($"Updating order item. Order Item ID: {orderItemUpdateRequest.OrderItemId}...");

            var orderItem = orderItemUpdateRequest.ToOrderItem();

            var updatedOrderItem = await _ordersItemsRepository.UpdateOrderItem(orderItem);

            if (updatedOrderItem == null)
            {
                return null;
            }

            _logger.LogInformation($"Order item updated successfully. Order Item ID: {updatedOrderItem.OrderItemId}.");

            return updatedOrderItem.ToOrderItemResponse();
        }
    }
}


