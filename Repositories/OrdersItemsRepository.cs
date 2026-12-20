using Entities;
using Entities.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RepositoryContracts.Interfaces;

namespace Repositories
{
    public class OrdersItemsRepository : IOrdersItemsRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<OrdersItemsRepository> _logger;

        public OrdersItemsRepository(ApplicationDbContext applicationDbContext, ILogger<OrdersItemsRepository> logger)
        {
            _db = applicationDbContext;
            _logger = logger;
        }

        public async Task<OrderItem> AddOrderItem(OrderItem orderItem)
        {
            _logger.LogInformation("Adding order item to the database...");

            _db.OrdersItems.Add(orderItem);

            var order = await _db.Orders.Include(order => order.OrderItems).FirstOrDefaultAsync(order => order.OrderId == orderItem.OrderId);

            if (order != null)
                order.TotalAmount += orderItem.TotalPrice;

            await _db.SaveChangesAsync();

            _logger.LogInformation("Order item with ID {OrderItemId} added to the database.", orderItem.OrderItemId);

            return orderItem;
        }

        public async Task<bool> DeleteOrderItemByOrderItemId(Guid orderId, Guid orderItemId)
        {

            _logger.LogInformation("Deleting order item from the database...");

            OrderItem? orderItem = await _db.OrdersItems
                .FirstOrDefaultAsync(oi =>
                    oi.OrderItemId == orderItemId &&
                    oi.OrderId == orderId);

            if (orderItem == null)
            {
                _logger.LogWarning($"Order item not found with ID: {orderItemId}.");
                return false;
            }

            var order = await _db.Orders.Include(order => order.OrderItems).FirstOrDefaultAsync(order => order.OrderId == orderId);

            if (order != null)
                order.TotalAmount -= orderItem.TotalPrice;

            _db.OrdersItems.Remove(orderItem);

            await _db.SaveChangesAsync();

            _logger.LogInformation("Order item with ID {OrderItemId} deleted from the database.", orderItemId);

            return true;
        }

        public async Task<List<OrderItem>> GetAllOrderItems()
        {
            _logger.LogInformation("Retrieving all order items...");

            var orderItems = await _db.OrdersItems.OrderBy(temp => temp.OrderId).ToListAsync();

            _logger.LogInformation($"Retrieved {orderItems.Count} order items successfully.");

            return orderItems;
        }

        public async Task<OrderItem?> GetOrderItemByOrderItemId(Guid orderItemId)
        {
            _logger.LogInformation("Retrieving order item by OrderItemId...");

            OrderItem? orderItem = await _db.OrdersItems
                .FirstOrDefaultAsync(oi =>
                    oi.OrderItemId == orderItemId);

            if (orderItem == null)
                _logger.LogWarning($"Order item not found with ID: {orderItemId}.");

            else
                _logger.LogInformation("Order item retrieved successfully.");


            return orderItem;
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId)
        {
            _logger.LogInformation("Retrieving order items by OrderId...");

            var orderItems = await _db.OrdersItems.Where(oi => oi.OrderId == orderId).ToListAsync();

            _logger.LogInformation($"Retrieved {orderItems.Count} order items associated with OrderId: {orderId}.");

            return orderItems;
        }

        public async Task<OrderItem?> UpdateOrderItem(OrderItem orderItem)
        {
            _logger.LogInformation("Updating order item in the database...");

            OrderItem? existingOrderItem = await _db.OrdersItems.FindAsync(orderItem.OrderItemId);

            if (existingOrderItem == null)
            {
                _logger.LogWarning(
                    "Order item with ID {OrderItemId} not found.",
                    orderItem.OrderItemId);

                return null;
            }

            if (existingOrderItem.OrderId != orderItem.OrderId)
                return null;

            var order = await _db.Orders.FirstOrDefaultAsync(
                order => order.OrderId == existingOrderItem.OrderId);

            if (order != null)
            {
                var beforeTotalAmount = order.TotalAmount - existingOrderItem.TotalPrice;

                existingOrderItem.ProductName = orderItem.ProductName;
                existingOrderItem.Quantity = orderItem.Quantity;
                existingOrderItem.UnitPrice = orderItem.UnitPrice;
                existingOrderItem.TotalPrice = orderItem.TotalPrice;

                order.TotalAmount = beforeTotalAmount + orderItem.TotalPrice;
            }

            await _db.SaveChangesAsync();

            _logger.LogInformation("Order item with ID {OrderItemId} updated in the database.", orderItem.OrderItemId);

            return existingOrderItem;
        }
    }
}
