using BasicEcommerce.Models;
using System.ComponentModel.DataAnnotations;

namespace BasicEcommerce.Models.Order
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        [Range(1, 10000)]
        public int Quantity { get; set; }

        [Required]
        public double UnitPrice { get; set; }
    }
}