using Entities;
using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.DTO
{
    public class OrderUpdateRequest
    {
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(50, ErrorMessage = "The CustomerName field must not exceed 50 characters.")]
        public string? CustomerName { get; set; }


        [Required(ErrorMessage = "The OrderNumber field is required.")]
        [RegularExpression(@"(?i)^ORD_\d{4}_\d+$", ErrorMessage = "Invalid Order Number format.")]
        public string? OrderNumber { get; set; }

        public Order ToOrder()
        {
            return new Order
            {
                OrderId = OrderId,
                CustomerName = CustomerName,
                OrderNumber = OrderNumber,
            };
        }
    }
}
