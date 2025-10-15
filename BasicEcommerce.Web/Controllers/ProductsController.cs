using BasicEcommerce.Models;
using BasicEcommerce.Repositories;
using BasicEcommerce.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;

namespace BasicEcommerce.Web.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IRepository<Category> _categoryRepository;

        public ProductsController(IProductRepository productRepository, IRepository<Category> categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // GET: Products
        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber = 1, int pageSize = 10)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["BrandSortParm"] = sortOrder == "Brand" ? "brand_desc" : "Brand";
            ViewData["CurrentFilter"] = searchString;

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


        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _productRepository.GetProductWithBrandAsync(id.Value);
            if (product == null)
                return NotFound();

            return View(product);
        }


        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            await SetCategories(null);
            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name");
            return View();
        }


        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,BrandId")] Product product, int[] selectedCategoryIds, List<IFormFile> imageFiles)
        {
            ModelState.Remove("Brand");
            ModelState.Remove("Categories");
            if (ModelState.IsValid)
            {
                // handle image uploads
                if (imageFiles != null && imageFiles.Count > 0)
                {
                    var productImagePath = "/images/products/";
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + productImagePath);
                    Directory.CreateDirectory(uploadsFolder);

                    foreach (var imageFile in imageFiles)
                    {
                        if (imageFile.Length > 0)
                        {
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await imageFile.CopyToAsync(stream);
                            }

                            // create ProductImage entry
                            product.Images.Add(new ProductImage
                            {
                                Filename = uniqueFileName
                            });
                        }
                    }
                }

                var categories = _categoryRepository.GetAll().Result.ToList();
                product.Categories = categories.Where(x => selectedCategoryIds.Contains(x.Id)).ToList();
                await _productRepository.Add(product);
                await _productRepository.Save();
                return RedirectToAction(nameof(Index));
            }

            await SetCategories(null);

            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name", product.BrandId);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _productRepository.GetByIdAsync(id.Value);
            if (product == null)
                return NotFound();

            var productImagePath = "/images/products/";

            ProductViewModel productView = new ProductViewModel
            {
                Product = product,
                ExistingImages = product.Images
                    .Select(i => new ProductImageViewModel
                    {
                        Id = i.Id,
                        ImageUrl = productImagePath + i.Filename
                    }).ToList()
            };

            await SetCategories(product);
            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name", product.BrandId);
            return View(productView);
        }


        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model, int[] selectedCategoryIds, [Bind("imageFiles")] List<IFormFile> imageFiles)
        {
            //if (id != product.Id)
            //    return NotFound();
            ModelState.Remove("Product.Brand");
            ModelState.Remove("Product.Categories");
            if (ModelState.IsValid)
            {
                try
                {
                    var product = model.Product;

                    var dbProduct = await _productRepository.GetByIdAsync(product.Id);
                    if (dbProduct == null)
                        return NotFound();
                    dbProduct.Name = product.Name;
                    dbProduct.Description = product.Description;
                    dbProduct.Price = product.Price;
                    dbProduct.BrandId = product.BrandId;

                    var categories = _categoryRepository.GetAll().Result.ToList();
                    dbProduct.Categories.Clear();
                    dbProduct.Categories.AddRange(categories.Where(x => selectedCategoryIds.Contains(x.Id)).ToList());

                    var productImagePath = "/images/products/";
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + productImagePath);

                    // --- Delete selected images ---
                    if (model.ImagesToDelete != null && model.ImagesToDelete.Any())
                    {
                        var imagesToRemove = dbProduct.Images
                            .Where(i => model.ImagesToDelete.Contains(i.Id))
                            .ToList();

                        foreach (var img in imagesToRemove)
                        {
                            var filePath = Path.Combine(uploadsFolder, img.Filename);
                            if (System.IO.File.Exists(filePath))
                            {
                                try { System.IO.File.Delete(filePath); } catch { /* log if needed */ }
                            }
                            var toDelete = dbProduct.Images.FirstOrDefault(x => x.Id == img.Id);

                            if (toDelete != null)
                            {
                                dbProduct.Images.Remove(toDelete);
                            }
                        }
                    }

                    if (imageFiles != null && imageFiles.Count > 0)
                    {
                        Directory.CreateDirectory(uploadsFolder);

                        foreach (var imageFile in imageFiles)
                        {
                            if (imageFile.Length > 0)
                            {
                                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await imageFile.CopyToAsync(stream);
                                }

                                // create ProductImage entry
                                dbProduct.Images.Add(new ProductImage
                                {
                                    Filename = uniqueFileName
                                });
                            }
                        }
                    }

                    await _productRepository.Update(dbProduct);
                    await _productRepository.Save();
                }
                catch
                {
                    if (!await _productRepository.ExistsAsync(model.Product.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await SetCategories(model.Product);
            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name", model.Product.BrandId);
            return View(model.Product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _productRepository.GetProductWithBrandAsync(id.Value);
            if (product == null)
                return NotFound();

            return View(product);
        }


        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                var productImagePath = "/images/products/";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + productImagePath);

                await _productRepository.Remove(product, uploadsFolder);
                await _productRepository.Save();
            }
            return RedirectToAction(nameof(Index));
        }

        private Task SetCategories(Product product)
        {
            var categories = _categoryRepository.GetAll().Result.ToList();
            ViewData["CategoryList"] = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = product != null && product.Categories.Any(x => x.Id == c.Id)
            }).ToList();
            return Task.CompletedTask;
        }
    }
}
