using BasicEcommerce.Models;

namespace BasicEcommerce.Web.Models
{
    public class ProductViewModel
    {
        public Product Product { get; set; }

        // Existing images
        public List<ProductImageViewModel> ExistingImages { get; set; } = new();

        // IDs of images marked for deletion
        public List<int>? ImagesToDelete { get; set; } = new();
    }
}
