using BasicEcommerce.DataAccess.Data;
using BasicEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicEcommerce.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly BasicCommerceDbContext _db;

        public ProductRepository(BasicCommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Products.AnyAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Brand>> GetBrandsAsync()
        {
            return await _db.Brands.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.Where(x => x.Id == id)
                .Include(x => x.Categories)
                .Include(x => x.Images)
                .FirstOrDefaultAsync();
        }

        public async Task<(IEnumerable<Product>, int)> GetPagedProductsAsync(string search, string sort, int page, int pageSize)
        {
            var query = _db.Products
                .Include(p => p.Brand)
                .Include(x => x.Images)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    (p.Description != null && p.Description.Contains(search)) ||
                    p.Brand.Name.Contains(search));
            }

            // Sorting
            query = sort switch
            {
                "name_desc" => query.OrderByDescending(p => p.Name),
                "Price" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "Brand" => query.OrderBy(p => p.Brand.Name),
                "brand_desc" => query.OrderByDescending(p => p.Brand.Name),
                _ => query.OrderBy(p => p.Name),
            };

            var totalCount = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, totalCount);
        }

        public async Task<Product?> GetProductWithBrandAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task Remove(Product product, string rootPath)
        {
            if (product.Images != null && product.Images.Count > 0)
            {
                foreach (var image in product.Images)
                {
                    var imagePath = Path.Combine(rootPath, image.Filename);

                    if (System.IO.File.Exists(imagePath))
                    {
                        try
                        {
                            System.IO.File.Delete(imagePath);
                        }
                        catch (Exception ex)
                        {
                            // Optional: log warning instead of throwing
                            Console.WriteLine($"Error deleting image: {ex.Message}");
                        }
                    }
                }

                // Remove from database
                _db.ProductImages.RemoveRange(product.Images);
            }

            return base.Remove(product);
        }
    }
}
