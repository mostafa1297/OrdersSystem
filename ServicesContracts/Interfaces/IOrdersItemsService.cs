using ServicesContracts.DTO;

namespace ServicesContracts.Interfaces
{
    public interface IOrdersItemsService
    {
        Task<OrderItemResponse?> AddOrderItem(Guid orderId, OrderItemAddRequest orderItemAddRequest);
        Task<bool> DeleteOrderItemByOrderItemId(Guid orderId, Guid orderItemId);
        Task<List<OrderItemResponse>> GetAllOrderItems();
        Task<List<OrderItemResponse>> GetOrderItemsByOrderId(Guid orderId);
        Task<OrderItemResponse?> GetOrderItemByOrderItemId(Guid orderItemId);
        Task<OrderItemResponse?> UpdateOrderItem(OrderItemUpdateRequest orderItem);
    }
}
