using Entities;

namespace RepositoryContracts.Interfaces
{
    public interface IOrdersItemsRepository
    {
        Task<OrderItem> AddOrderItem(OrderItem orderItem);
        Task<bool> DeleteOrderItemByOrderItemId(Guid orderId, Guid orderItemId);
        Task<List<OrderItem>> GetAllOrderItems();
        Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId);
        Task<OrderItem?> GetOrderItemByOrderItemId(Guid orderItemId);
        Task<OrderItem?> UpdateOrderItem(OrderItem orderItem);
    }
}
