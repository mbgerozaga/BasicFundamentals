using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasicEcommerce.Models
{
    public class ProductImage
    {
        [Key]
        public int Id { get; set; }
        public required string Filename { get; set; }
        public bool IsPrimary { get; set; }

        [ForeignKey("ProductId")]
        public int ProductId { get; set; }
    }
}
