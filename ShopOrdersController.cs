using ECommerce.Web.Data;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers
{
    [Authorize(Roles = "ShopOwner")]
    public class ShopOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public ShopOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // Finds the shop of the logged-in owner (or null if none)
        private async Task<Shop?> GetMyShopAsync()
        {
            int ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await _context.Shops.FirstOrDefaultAsync(s => s.OwnerUserId == ownerId);
        }

        // Which status changes are allowed
        private static bool CanMove(OrderStatus from, OrderStatus to)
        {
            return (from, to) switch
            {
                (OrderStatus.Pending, OrderStatus.Accepted) => true,
                (OrderStatus.Pending, OrderStatus.Cancelled) => true,
                (OrderStatus.Accepted, OrderStatus.OutForDelivery) => true,
                (OrderStatus.Accepted, OrderStatus.Cancelled) => true,
                (OrderStatus.OutForDelivery, OrderStatus.Delivered) => true,
                _ => false
            };
        }

        // Shows all orders of my shop, newest first
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .Where(o => o.ShopId == shop.Id)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            ViewBag.ShopName = shop.Name;
            return View("~/Views/ShopOrders/Index.cshtml", orders);
        }

        // Changes the status of one order of my shop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
        {
            var shop = await GetMyShopAsync();
            if (shop == null)
            {
                return RedirectToAction("Create", "Shop");
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.ShopId == shop.Id);
            if (order == null)
            {
                return NotFound();
            }

            if (!CanMove(order.Status, status))
            {
                TempData["OrderMessage"] = $"Order #{order.Id}: this status change is not allowed.";
                return RedirectToAction(nameof(Index));
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}