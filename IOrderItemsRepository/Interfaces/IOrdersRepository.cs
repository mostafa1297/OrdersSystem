using Entities;
using System.Linq.Expressions;

namespace RepositoryContracts.Interfaces
{
    public interface IOrdersRepository
    {
        Task<Order> AddOrder(Order order);
        Task<bool> DeleteOrderByOrderId(Guid orderId);
        Task<List<Order>> GetAllOrders();
        Task<List<Order>> GetFilteredOrders(Expression<Func<Order, bool>> predicate);
        Task<Order?> GetOrderByOrderId(Guid orderId);
        Task<Order?> UpdateOrder(Order order);
    }
}
