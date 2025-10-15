using BasicEcommerce.Models;

namespace BasicEcommerce.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<(IEnumerable<Product>, int)> GetPagedProductsAsync(string search, string sort, int page, int pageSize);
        Task<Product?> GetProductWithBrandAsync(int id);
        Task<IEnumerable<Brand>> GetBrandsAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task Remove(Product product, string rootPath);
    }
}
