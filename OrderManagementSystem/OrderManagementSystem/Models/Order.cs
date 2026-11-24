using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public enum OrderStatus
    {
        New,
        InProgress,
        Completed,
        Canceled
    }

    public class Order
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a customer.")]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.New;

        public List<OrderItem> OrderItems { get; set; } = new();

        [NotMapped]
        public decimal TotalAmount =>
            OrderItems.Sum(item => item.Subtotal);
    }
}
