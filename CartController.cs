using ECommerce.Web.Data;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // Id of the logged-in user, read from the cookie
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Shows my cart
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _context.CartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Shop)
                .Where(c => c.UserId == CurrentUserId)
                .OrderBy(c => c.Product!.Name)
                .ToListAsync();

            return View(items);
        }

        // Adds one product to my cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, string? returnUrl)
        {
            var product = await _context.Products
                .Include(p => p.Shop)
                .FirstOrDefaultAsync(p => p.Id == productId
                    && p.InStock
                    && p.Shop!.IsApproved
                    && p.Shop.IsOpen);

            if (product == null)
            {
                return NotFound();
            }

            int userId = CurrentUserId;

            // Cart can hold products from one shop only
            var otherShopItems = await _context.CartItems
                .Where(c => c.UserId == userId && c.Product!.ShopId != product.ShopId)
                .ToListAsync();

            if (otherShopItems.Count > 0)
            {
                TempData["CartMessage"] =
                    "Your cart has items from another shop. Clear the cart first to add items from this shop.";
                return RedirectToAction(nameof(Index));
            }

            var existing = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (existing == null)
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = 1
                });
            }
            else if (existing.Quantity < 20)
            {
                existing.Quantity++;
            }

            await _context.SaveChangesAsync();

            // Go back to the shop page the user came from
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        // Changes quantity of one cart row (1 to 20)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == CurrentUserId);

            if (item == null)
            {
                return NotFound();
            }

            if (quantity < 1) quantity = 1;
            if (quantity > 20) quantity = 20;

            item.Quantity = quantity;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Removes one row from my cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == CurrentUserId);

            if (item == null)
            {
                return NotFound();
            }

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Empties my whole cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var items = await _context.CartItems
                .Where(c => c.UserId == CurrentUserId)
                .ToListAsync();

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}