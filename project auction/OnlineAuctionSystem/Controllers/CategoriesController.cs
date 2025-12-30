using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// CategoriesController displays items by category
    /// </summary>
    [Authorize] // Must be logged in
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Categories/Items/5
        // Show all items in a specific category
        [HttpGet]
        public async Task<IActionResult> Items(int id)
        {
            // Get category
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Get all active items in this category
            var items = await _context.Items
                .Include(i => i.Seller)
                .Include(i => i.Bids)
                .Where(i => i.CategoryId == id && i.BidStatus == "A" && i.BidEndDate > DateTime.Now)
                .OrderByDescending(i => i.BidStartDate)
                .ToListAsync();

            ViewBag.CategoryName = category.CategoryName;
            return View(items);
        }
    }
}
