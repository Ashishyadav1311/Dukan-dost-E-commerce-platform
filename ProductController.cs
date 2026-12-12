using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers
{
    [Authorize(Roles = "ShopOwner")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // Finds the shop of the logged-in owner (or null if none)
        private async Task<Shop?> GetMyShopAsync()
        {
            int ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await _context.Shops.FirstOrDefaultAsync(s => s.OwnerUserId == ownerId);
        }

        // Fills the category dropdown
        private async Task LoadCategoriesAsync()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name");
        }

        // Shows all products of my shop
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.ShopId == shop.Id)
                .OrderBy(p => p.Name)
                .ToListAsync();

            ViewBag.ShopName = shop.Name;
            return View(products);
        }

        // Shows the empty Add Product form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            await LoadCategoriesAsync();
            return View(new ProductViewModel());
        }

        // Runs when the owner clicks Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Unit = model.Unit,
                InStock = model.InStock,
                CategoryId = model.CategoryId,
                ShopId = shop.Id
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // Flips InStock: available becomes finished, finished becomes available
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStock(int id)
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.ShopId == shop.Id);
            if (product == null)
            {
                return NotFound();
            }

            product.InStock = !product.InStock;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // Removes a product from my shop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.ShopId == shop.Id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Shows the Edit form filled with the product's current data
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.ShopId == shop.Id);
            if (product == null)
            {
                return NotFound();
            }

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Unit = product.Unit,
                InStock = product.InStock,
                CategoryId = product.CategoryId
            };

            await LoadCategoriesAsync();
            return View(model);
        }
        // Runs when the owner clicks Save on the Edit form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.ShopId == shop.Id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.Unit = model.Unit;
            product.InStock = model.InStock;
            product.CategoryId = model.CategoryId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}