using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private async Task<List<CartItem>> GetCartAsync()
        {
            return await _context.CartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Shop)
                .Where(c => c.UserId == CurrentUserId)
                .ToListAsync();
        }

        private void FillSummary(List<CartItem> cart)
        {
            ViewBag.Items = cart;
            ViewBag.Total = cart.Sum(c => c.Product!.Price * c.Quantity);
        }

        // Lists my own orders, newest first
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Shop)
                .Include(o => o.Items)
                .Where(o => o.CustomerId == CurrentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        // Shows the address form with a cart summary
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = await GetCartAsync();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            FillSummary(cart);
            return View(new CheckoutViewModel());
        }

        // Creates the order from the cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = await GetCartAsync();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Re-check everything on the server, the cart may be old
            var shop = cart[0].Product!.Shop!;
            bool problem = !shop.IsApproved || !shop.IsOpen
                || cart.Any(c => !c.Product!.InStock || c.Product.ShopId != shop.Id);

            if (problem)
            {
                TempData["CartMessage"] =
                    "Some items are unavailable or the shop is closed. Please review your cart.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                FillSummary(cart);
                return View(model);
            }

            var order = new Order
            {
                CustomerId = CurrentUserId,
                ShopId = shop.Id,
                DeliveryAddress = model.DeliveryAddress,
                Phone = model.Phone,
                Note = model.Note,
                PaymentMode = "Cash on Delivery",
                Status = OrderStatus.Pending,
                Total = cart.Sum(c => c.Product!.Price * c.Quantity)
            };

            foreach (var c in cart)
            {
                order.Items.Add(new OrderItem
                {
                    ProductName = c.Product!.Name,
                    Unit = c.Product.Unit,
                    UnitPrice = c.Product.Price,
                    Quantity = c.Quantity
                });
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cart);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        // Thank-you page for my own order
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Shop)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == CurrentUserId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}