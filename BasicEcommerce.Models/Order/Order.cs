using System.ComponentModel.DataAnnotations;

namespace BasicEcommerce.Models.Order
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string UserId { get; set; } // For authenticated users

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}