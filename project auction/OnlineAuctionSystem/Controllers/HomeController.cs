using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models.ViewModels;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// HomeController displays the main dashboard for the auction system
    /// Shows categories, items, and search functionality
    /// </summary>
    [Authorize] // User must be logged in to access
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Home/Index
        // Main dashboard page
        public async Task<IActionResult> Index(string? searchQuery)
        {
            var viewModel = new HomeViewModel
            {
                SearchQuery = searchQuery
            };

            // Get all categories with count of active items
            viewModel.Categories = await _context.Categories
                .Select(c => new CategoryItemCount
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    ItemCount = c.Items.Count(i => i.BidStatus == "A" && i.BidEndDate > DateTime.Now)
                })
                .ToListAsync();

            // If there's a search query, find matching items
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var searchLower = searchQuery.ToLower();
                viewModel.FeaturedItems = await _context.Items
                    .Include(i => i.Category)
                    .Include(i => i.Seller)
                    .Where(i => i.BidStatus == "A" && 
                               i.BidEndDate > DateTime.Now &&
                               (i.ItemTitle.ToLower().Contains(searchLower) || 
                                i.ItemDescription.ToLower().Contains(searchLower)))
                    .OrderByDescending(i => i.BidStartDate)
                    .Take(20)
                    .ToListAsync();
            }
            else
            {
                // Show recently added items
                viewModel.FeaturedItems = await _context.Items
                    .Include(i => i.Category)
                    .Include(i => i.Seller)
                    .Where(i => i.BidStatus == "A" && i.BidEndDate > DateTime.Now)
                    .OrderByDescending(i => i.BidStartDate)
                    .Take(12)
                    .ToListAsync();
            }

            return View(viewModel);
        }
    }
}

