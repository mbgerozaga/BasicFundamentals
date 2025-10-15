using System.ComponentModel.DataAnnotations;

namespace BasicEcommerce.Web.Models
{
    public class ProductEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Range(0.01, 999999)]
        public double Price { get; set; }

        public int BrandId { get; set; }

        public List<ProductImageViewModel> ExistingImages { get; set; } = new();

        public List<IFormFile>? NewImages { get; set; }

        public List<int>? ImagesToDelete { get; set; } = new();
    }
}
