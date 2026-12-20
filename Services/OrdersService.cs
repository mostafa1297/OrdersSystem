using Entities;
using Microsoft.Extensions.Logging;
using RepositoryContracts.Interfaces;
using ServicesContracts.DTO;
using ServicesContracts.Interfaces;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;
        private readonly IOrdersItemsRepository _ordersItemsRepository;
        private readonly ILogger<OrdersService> _logger;
        public OrdersService(IOrdersRepository ordersRepository, IOrdersItemsRepository ordersItemsRepository, ILogger<OrdersService> logger)
        {
            _ordersRepository = ordersRepository;
            _ordersItemsRepository = ordersItemsRepository;
            _logger = logger;
        }

        public async Task<OrderResponse> AddOrder(OrderAddRequest orderAddRequest)
        {

            _logger.LogInformation("Adding a new order");

            var order = orderAddRequest.ToOrder();
            order.OrderId = Guid.NewGuid();
            order.OrderDate = DateTime.Now;

            var addedOrder = await _ordersRepository.AddOrder(order);
            var addedOrderResponse = addedOrder.ToOrderResponse();

            foreach (var item in orderAddRequest.OrderItems)
            {
                var orderItem = item.ToOrderItem();
                orderItem.OrderItemId = Guid.NewGuid();
                orderItem.OrderId = addedOrder.OrderId;

                var addedOrderItem = await _ordersItemsRepository.AddOrderItem(orderItem);

                addedOrderResponse.TotalAmount += addedOrderItem.TotalPrice;

                addedOrderResponse.OrderItems.Add(addedOrderItem.ToOrderItemResponse());
            }

            _logger.LogInformation("Order added successfully");

            return addedOrderResponse;
        }

        public async Task<bool> DeleteOrderByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Deleting order with ID: {orderId}");

            var isDeleted = await _ordersRepository.DeleteOrderByOrderId(orderId);

            if (isDeleted)
            {
                _logger.LogInformation($"Order with ID {orderId} deleted successfully");
            }
            else
            {
                _logger.LogWarning($"Order with ID {orderId} not found");
            }

            return isDeleted;
        }

        public async Task<List<OrderResponse>> GetAllOrders()
        {
            _logger.LogInformation("Retrieving all orders");

            var orders = await _ordersRepository.GetAllOrders();
            var orderResponses = orders.ToOrderResponseList();

            _logger.LogInformation("All orders retrieved successfully");

            return orderResponses;
        }

        public async Task<List<OrderResponse>> GetFilteredOrders(string searchBy, string? searchString)
        {
            _logger.LogInformation($"Filtering orders by {searchBy}: {searchString}");

            if (string.IsNullOrWhiteSpace(searchString))
            {
                return new List<OrderResponse>();
            }

            List<Order> filteredOrders;
            switch (searchBy)
            {
                case nameof(OrderResponse.CustomerName):

                    filteredOrders = await _ordersRepository.GetFilteredOrders(o => o.CustomerName != null &&
                    o.CustomerName.Contains(searchString));

                    break;

                case nameof(OrderResponse.OrderDate):

                    if (DateTime.TryParse(searchString, out DateTime searchDate))
                        filteredOrders = await _ordersRepository.GetFilteredOrders(o => o.OrderDate.Date == searchDate.Date);
                    else
                        filteredOrders = new List<Order>();

                    break;

                case nameof(OrderResponse.OrderNumber):

                    filteredOrders = await _ordersRepository.GetFilteredOrders(o => o.OrderNumber != null &&
                    o.OrderNumber.Contains(searchString));
                    break;

                default:
                    _logger.LogWarning($"Invalid search field: {searchBy}");
                    return new List<OrderResponse>();
            }

            var orderResponses = filteredOrders.ToOrderResponseList();

            _logger.LogInformation($"Filtered orders by {searchBy}: {searchString} retrieved successfully");

            return orderResponses;
        }

        public async Task<OrderResponse?> GetOrderByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Retrieving order with ID: {orderId}");

            var order = await _ordersRepository.GetOrderByOrderId(orderId);
            var orderResponse = order?.ToOrderResponse();

            if (orderResponse == null)
                _logger.LogWarning($"Order with ID {orderId} not found");

            else
                _logger.LogInformation($"Order with ID {orderId} retrieved successfully");

            return orderResponse;

        }

        public async Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderUpdateRequest)
        {
            _logger.LogInformation($"Updating order with ID: {orderUpdateRequest.OrderId}");

            var order = orderUpdateRequest.ToOrder();

            var updatedOrder = await _ordersRepository.UpdateOrder(order);

            if (updatedOrder == null)
                return null;

            var updatedOrderResponse = updatedOrder.ToOrderResponse();
            _logger.LogInformation($"Order with ID {orderUpdateRequest.OrderId} updated successfully");

            return updatedOrderResponse;
        }
    }
}
