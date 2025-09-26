using BasicEcommerce.Models;

public class ProductListViewModel
{
    public required IEnumerable<Product> Products { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public string? SearchString { get; set; }
    public string? SortOrder { get; set; }
}
