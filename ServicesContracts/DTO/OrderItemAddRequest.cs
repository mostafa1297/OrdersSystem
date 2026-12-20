using Entities;
using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.DTO
{
    public class OrderItemAddRequest
    {

        [Required(ErrorMessage = "Product Name is required.")]
        [StringLength(50, ErrorMessage = "The max Product Name length is 50")]
        public string? ProductName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be positive")]
        public int Quantity { get; set; }

        [Range(0.01, 999999999, ErrorMessage = "Unit Price must be positive")]
        public decimal UnitPrice { get; set; }

        public OrderItem ToOrderItem()
        {
            return new OrderItem()
            {
                ProductName = ProductName,
                Quantity = Quantity,
                UnitPrice = UnitPrice,
                TotalPrice = UnitPrice * Quantity
            };
        }
    }
}
