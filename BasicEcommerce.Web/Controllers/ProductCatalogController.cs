using BasicEcommerce.Models.Order;
using BasicEcommerce.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Drawing.Printing;

namespace BasicEcommerce.Web.Controllers
{
    [Authorize]
    public class ProductCatalogController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        // For demo: store order in session (replace with persistent storage for real use)
        private const string OrderSessionKey = "OrderDraft";

        public ProductCatalogController(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        // GET: ProductCatalog
        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber = 1, int pageSize = 10)
        {
            var (products, totalProducts) = await _productRepository.GetPagedProductsAsync(
            searchString, sortOrder, pageNumber, pageSize);

            var totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);

            var viewModel = new ProductListViewModel
            {
                Products = products,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                SearchString = searchString,
                SortOrder = sortOrder
            };

            return View(viewModel);
        }


        // POST: ProductCatalog/AddToOrder
        [HttpPost]
        public async Task<IActionResult> AddToOrder(int productId, int quantity = 1)
        {
            var product = await _productRepository.GetProductWithBrandAsync(productId);
            if (product == null)
                return NotFound();

            // Retrieve order draft from session
            var orderItems = HttpContext.Session.GetObject<List<OrderItem>>(OrderSessionKey) ?? new List<OrderItem>();

            var existing = orderItems.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity,
                    UnitPrice = product.Price
                });
            }

            HttpContext.Session.SetObject(OrderSessionKey, orderItems);

            TempData["Message"] = $"{product.Name} added to order list.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SaveOrder()
        {
            var orderItems = HttpContext.Session.GetObject<List<OrderItem>>(OrderSessionKey) ?? new List<OrderItem>();
            if (!orderItems.Any())
            {
                TempData["Message"] = "No items to save.";
                return RedirectToAction("OrderList");
            }

            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                UserId = User.Identity?.Name ?? "Guest",
                Items = orderItems.Select(x => new OrderItem { ProductId = x.ProductId, Quantity = x.Quantity, UnitPrice = x.UnitPrice }).ToList()
            };

            await _orderRepository.Add(order);
            await _orderRepository.Save();

            HttpContext.Session.Remove(OrderSessionKey);
            TempData["Message"] = "Order saved successfully.";

            return RedirectToAction("OrderList");
        }

        [HttpPost]
        public IActionResult RemoveFromOrder(int productId)
        {
            var orderItems = HttpContext.Session.GetObject<List<OrderItem>>(OrderSessionKey) ?? new List<OrderItem>();
            var item = orderItems.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                orderItems.Remove(item);
                HttpContext.Session.SetObject(OrderSessionKey, orderItems);
                TempData["Message"] = $"Removed {item.Product?.Name ?? "item"} from order list.";
            }
            return RedirectToAction("OrderList");
        }

        [HttpPost]
        public IActionResult ClearOrder()
        {
            HttpContext.Session.Remove(OrderSessionKey);
            TempData["Message"] = "Order list cleared.";
            return RedirectToAction("OrderList");
        }

        // GET: ProductCatalog/OrderList
        public IActionResult OrderList()
        {
            var orderItems = HttpContext.Session.GetObject<List<OrderItem>>(OrderSessionKey) ?? new List<OrderItem>();
            return View(orderItems);
        }
    }
}
