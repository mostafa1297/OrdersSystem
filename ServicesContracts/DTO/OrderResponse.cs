using Entities;
using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.DTO
{
    public class OrderResponse
    {
        public Guid OrderId { get; set; }
        public string? OrderNumber { get; set; }  
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemResponse> OrderItems { get; set; } = new List<OrderItemResponse>();


        public override bool Equals(object? obj)
        {
            if (obj is null)
                return false;

            if (obj.GetType() != typeof(OrderResponse))
                return false;

            var orderResponse = (OrderResponse)obj;

            if (orderResponse.OrderId == OrderId)
                return true;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrderId);
        }
    }

    public static class OrderExtentions
    {
        public static OrderResponse ToOrderResponse(this Order order)
        {
            return new OrderResponse()
            {
                OrderId = order.OrderId,
                OrderNumber = order.OrderNumber,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,

                OrderItems = order.OrderItems
            .Select(item => item.ToOrderItemResponse())
            .ToList()
            };


        }

        public static List<OrderResponse> ToOrderResponseList(this List<Order> orders)
        {
            var orderResponses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                orderResponses.Add(order.ToOrderResponse());
            }
            return orderResponses;
        }
    }
}

