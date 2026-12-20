using Entities;
using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.DTO
{
    public class OrderAddRequest
    {
        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(50, ErrorMessage = "The max Customer Name length is 50")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "The OrderNumber field is required.")]
        [RegularExpression(@"(?i)^ORD_\d{4}_\d+$",ErrorMessage = "Invalid Order Number format.")]
        public string? OrderNumber { get; set; }

        [Required(ErrorMessage = "Order Items are required.")]
        [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
        public List<OrderItemAddRequest> OrderItems { get; set; } = new List<OrderItemAddRequest>();


        public Order ToOrder()
        {
            return new Order()
            {
                CustomerName = CustomerName,
                TotalAmount = 0,
                OrderNumber = OrderNumber
            };
        }
    }
}
