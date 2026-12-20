using Entities;
using Entities.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RepositoryContracts.Interfaces;
using System.Linq.Expressions;

namespace Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<OrdersRepository> _logger;

        public OrdersRepository(ApplicationDbContext applicationDbContext, ILogger<OrdersRepository> logger)
        {
            _db = applicationDbContext;
            _logger = logger;
        }

        public async Task<Order> AddOrder(Order order)
        {
            _logger.LogInformation("Adding order to the database...");

            _db.Orders.Add(order);

            await _db.SaveChangesAsync();

            _logger.LogInformation("Order added successfully.");

            return order;
        }

        public async Task<bool> DeleteOrderByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Deleting order with ID: {orderId}...");

            Order? order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                _logger.LogWarning($"Order not found with ID: {orderId}.");
                return false;
            }

            _db.Orders.Remove(order);

            await _db.SaveChangesAsync();

            _logger.LogInformation($"Order deleted successfully. ID: {orderId}.");

            return true;
        }

        public async Task<List<Order>> GetAllOrders()
        {
            _logger.LogInformation("Retrieving all orders...");

            List<Order> orders = await _db.Orders.Include(order => order.OrderItems).OrderByDescending(order => order.OrderDate).ToListAsync();

            _logger.LogInformation($"Retrieved {orders.Count} orders successfully.");

            return orders;
        }

        public async Task<List<Order>> GetFilteredOrders(Expression<Func<Order, bool>> predicate)
        {
            _logger.LogInformation("Retrieving filtered orders...");

            var filteredOrders = await _db.Orders
                .Include(o => o.OrderItems)
                .Where(predicate)
                .OrderByDescending(temp => temp.OrderDate)
                .ToListAsync();

            _logger.LogInformation($"Retrieved {filteredOrders.Count} filtered orders successfully.");

            return filteredOrders;
        }

        public async Task<Order?> GetOrderByOrderId(Guid orderId)
        {
            _logger.LogInformation($"Retrieving order with ID: {orderId}...");

            Order? order = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                _logger.LogWarning($"Order not found with ID: {orderId}.");
                return null;
            }

            _logger.LogInformation($"Order retrieved successfully. ID: {orderId}.");
            return order;
        }

        public async Task<Order?> UpdateOrder(Order order)
        {
            _logger.LogInformation($"Updating order with ID: {order.OrderId}...");

            var existingOrder = await _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == order.OrderId);

            if (existingOrder == null)
            {
                _logger.LogWarning($"Order not found with ID: {order.OrderId}.");
                return null;
            }

            existingOrder.OrderNumber = order.OrderNumber;
            existingOrder.CustomerName = order.CustomerName;

            await _db.SaveChangesAsync();

            _logger.LogInformation($"Order updated successfully. ID: {order.OrderId}.");

            return existingOrder;
        }
    }
}
