using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BasicEcommerce.DataAccess.Data;
using BasicEcommerce.Models;
using BasicEcommerce.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace BasicEcommerce.Web.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // GET: Products
        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber = 1, int pageSize = 2)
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
            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name");
            return View();
        }


        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,BrandId")] Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepository.Add(product);
                await _productRepository.Save();
                return RedirectToAction(nameof(Index));
            }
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

            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name", product.BrandId);
            return View(product);
        }


        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,BrandId")] Product product)
        {
            if (id != product.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _productRepository.Update(product);
                    await _productRepository.Save();
                }
                catch
                {
                    if (!await _productRepository.ExistsAsync(product.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(await _productRepository.GetBrandsAsync(), "Id", "Name", product.BrandId);
            return View(product);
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
                await _productRepository.Remove(product);
                await _productRepository.Save();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
