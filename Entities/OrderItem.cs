using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class OrderItem
    {
        [Key]
        public Guid OrderItemId { get; set; }

        [ForeignKey("Order")]
        public Guid OrderId { get; set; }

        public Order? Order { get; set; }

        [Required(ErrorMessage = "Product Name is required.")]
        [StringLength(50, ErrorMessage = "The max Product Name length is 50")]
        public string? ProductName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be positive")]
        public int Quantity { get; set; }

        [Range(0.01, 999999999, ErrorMessage = "Unit Price must be positive")]
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}











