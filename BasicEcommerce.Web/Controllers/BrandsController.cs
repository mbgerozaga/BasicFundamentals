using BasicEcommerce.DataAccess.Data;
using BasicEcommerce.Models;
using BasicEcommerce.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Converters;

namespace BasicEcommerce.Web.Controllers
{
    [Authorize]
    public class BrandsController : Controller
    {
        private readonly IRepository<Brand> _brandRepository;
        private readonly IRepository<Country> _countryRepository;

        public BrandsController(IRepository<Brand> brandRepository, IRepository<Country> countryRepository)
        {
            _brandRepository = brandRepository;
            _countryRepository = countryRepository;
        }

        // GET: Brands
        public async Task<IActionResult> Index()
        {
            return View(await _brandRepository.GetAll("Country"));
        }

        // GET: Brands/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _brandRepository.Get(x => x.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            return View(brand);
        }

        // GET: Brands/Create
        public async Task<IActionResult> Create()
        {
            var countries = await _countryRepository.GetAll();
            ViewData["CountryId"] = new SelectList(countries, "Id", "Name");
            return View();
        }

        // POST: Brands/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,CountryId")] Brand brand)
        {
            if (ModelState.IsValid)
            {
                await _brandRepository.Add(brand);
                await _brandRepository.Save();
                return RedirectToAction(nameof(Index));
            }

            await SetCountries(brand);
            return View(brand);
        }

        // GET: Brands/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _brandRepository.Get(x => x.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            await SetCountries(brand);
            return View(brand);
        }

        // POST: Brands/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,CountryId")] Brand brand)
        {
            if (id != brand.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _brandRepository.Update(brand);
                    await _brandRepository.Save();
                    await SetCountries(brand);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await BrandExists(brand.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            await SetCountries(brand);
            return View(brand);
        }

        // GET: Brands/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var brand = await _brandRepository.Get(x => x.Id == id);

            if (brand == null)
            {
                return NotFound();
            }

            return View(brand);
        }

        // POST: Brands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var brand = await _brandRepository.Get(x => x.Id == id);

            if (brand != null)
            {
                await _brandRepository.Remove(brand);
                await _brandRepository.Save();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> BrandExists(int id)
        {
            var brand = await _brandRepository.Get(x => x.Id == id);
            return brand != null;
        }

        private async Task SetCountries(Brand brand)
        {
            var countries = await _countryRepository.GetAll();
            ViewData["CountryId"] = new SelectList(countries, "Id", "Name", brand.CountryId);
        }
    }
}
