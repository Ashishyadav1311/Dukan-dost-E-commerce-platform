using ECommerce.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Controllers
{
    public class StoreController : Controller
    {
        private readonly AppDbContext _context;

        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        // Shows approved, open shops. If "search" has text, filters by shop name or area.
        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Shops.Where(s => s.IsApproved && s.IsOpen);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(s => s.Name.Contains(search) || s.Area.Contains(search));
            }

            var shops = await query.OrderBy(s => s.Name).ToListAsync();

            ViewBag.Search = search;
            return View(shops);
        }

        // Shows one shop with all its products and prices
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var shop = await _context.Shops
                .Include(s => s.Products)
                    .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsApproved && s.IsOpen);

            if (shop == null)
            {
                return NotFound();
            }

            return View(shop);
        }
    }
}