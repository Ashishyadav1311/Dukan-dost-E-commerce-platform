using ECommerce.Web.Data;
using ECommerce.Web.Models;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers
{
    [Authorize(Roles = "ShopOwner")]
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;

        public ShopController(AppDbContext context)
        {
            _context = context;
        }

        // Shows the empty Create Shop form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        // Shows the offer form for my shop
        [HttpGet]
        public async Task<IActionResult> Offer()
        {
            int ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var shop = await _context.Shops.FirstOrDefaultAsync(s => s.OwnerUserId == ownerId);
            if (shop == null)
            {
                return RedirectToAction(nameof(Create));
            }

            return View(new OfferViewModel { OfferText = shop.OfferText });
        }

        // Saves the offer text of my shop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Offer(OfferViewModel model)
        {
            int ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var shop = await _context.Shops.FirstOrDefaultAsync(s => s.OwnerUserId == ownerId);
            if (shop == null)
            {
                return RedirectToAction(nameof(Create));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            shop.OfferText = string.IsNullOrWhiteSpace(model.OfferText) ? null : model.OfferText.Trim();
            await _context.SaveChangesAsync();

            TempData["OfferMessage"] = "Offer saved.";
            return RedirectToAction(nameof(Offer));
        }

        // Runs when the owner clicks the Save button
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShopViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Get the logged-in user's id from the cookie
            int ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // One owner can have only one shop
            bool alreadyHasShop = await _context.Shops.AnyAsync(s => s.OwnerUserId == ownerId);
            if (alreadyHasShop)
            {
                ModelState.AddModelError("", "You already have a shop");
                return View(model);
            }

            var shop = new Shop
            {
                Name = model.Name,
                Area = model.Area,
                Address = model.Address,
                Phone = model.Phone,
                WhatsAppNumber = model.WhatsAppNumber,
                OwnerUserId = ownerId,
                IsOpen = true,
                IsApproved = false
            };

            _context.Shops.Add(shop);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}