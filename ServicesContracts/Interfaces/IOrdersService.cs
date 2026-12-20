using ServicesContracts.DTO;

namespace ServicesContracts.Interfaces
{
    public interface IOrdersService
    {
        Task<OrderResponse> AddOrder(OrderAddRequest orderAddRequest);
        Task<bool> DeleteOrderByOrderId(Guid orderId);
        Task<List<OrderResponse>> GetAllOrders();
        Task<List<OrderResponse>> GetFilteredOrders(string searchBy, string? searchString);
        Task<OrderResponse?> GetOrderByOrderId(Guid orderId);
        Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderUpdateRequest);
    }
}
