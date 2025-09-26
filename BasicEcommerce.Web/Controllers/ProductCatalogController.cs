using BasicEcommerce.Models.Order;
using BasicEcommerce.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAll(includeProperties: "Brand");
            return View(products);
        }

        // POST: ProductCatalog/AddToOrder
        [HttpPost]
        public async Task<IActionResult> AddToOrder(int productId, int quantity = 1)
        {
            var product = await _productRepository.Get(x => x.Id == productId);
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
                Items = orderItems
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
