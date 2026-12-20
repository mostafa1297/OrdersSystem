using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Order
    {
        [Key]
        public Guid OrderId { get; set; }

        [RegularExpression(@"(?i)^ORD_\d{4}_\d+$")]
        public string? OrderNumber { get; set; }

        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(50, ErrorMessage = "The max Customer Name length is 50")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Order Date is required")]
        public DateTime OrderDate { get; set; }

        [Range(0.01, 999999999, ErrorMessage = "Total Amount must be positive")]
        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}








