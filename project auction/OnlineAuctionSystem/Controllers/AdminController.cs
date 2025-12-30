using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// AdminController provides administrative functions
    /// Only users with Admin role can access these functions
    /// </summary>
    [Authorize(Roles = "Admin")] // Only admins can access
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<AdminController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Admin/Index
        // Admin dashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Get statistics
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalItems = await _context.Items.CountAsync();
            ViewBag.ActiveAuctions = await _context.Items
                .CountAsync(i => i.BidStatus == "A" && i.BidEndDate > DateTime.Now);
            ViewBag.TotalBids = await _context.Bids.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            return View();
        }

        // GET: /Admin/ManageUsers
        // Show all users with block/unblock functionality
        [HttpGet]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        // POST: /Admin/BlockUser/userId
        // Block a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Don't allow blocking admin
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (isAdmin)
            {
                TempData["ErrorMessage"] = "Cannot block an admin user.";
                return RedirectToAction(nameof(ManageUsers));
            }

            user.IsBlocked = true;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation($"User {user.Email} was blocked by admin");
            TempData["SuccessMessage"] = $"User {user.Name} has been blocked.";

            return RedirectToAction(nameof(ManageUsers));
        }

        // POST: /Admin/UnblockUser/userId
        // Unblock a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsBlocked = false;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation($"User {user.Email} was unblocked by admin");
            TempData["SuccessMessage"] = $"User {user.Name} has been unblocked.";

            return RedirectToAction(nameof(ManageUsers));
        }

        // GET: /Admin/ManageCategories
        // Show all categories with create/merge functionality
        [HttpGet]
        public async Task<IActionResult> ManageCategories()
        {
            var categories = await _context.Categories
                .Include(c => c.Items)
                .ToListAsync();

            return View(categories);
        }

        // POST: /Admin/CreateCategory
        // Create a new category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                TempData["ErrorMessage"] = "Category name is required.";
                return RedirectToAction(nameof(ManageCategories));
            }

            // Check if category already exists
            var exists = await _context.Categories
                .AnyAsync(c => c.CategoryName.ToLower() == categoryName.ToLower());

            if (exists)
            {
                TempData["ErrorMessage"] = "A category with this name already exists.";
                return RedirectToAction(nameof(ManageCategories));
            }

            var category = new Category
            {
                CategoryName = categoryName
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Category '{categoryName}' created by admin");
            TempData["SuccessMessage"] = $"Category '{categoryName}' created successfully.";

            return RedirectToAction(nameof(ManageCategories));
        }

        // POST: /Admin/MergeCategories
        // Merge one category into another (move all items from source to target)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MergeCategories(int sourceId, int targetId)
        {
            if (sourceId == targetId)
            {
                TempData["ErrorMessage"] = "Cannot merge a category with itself.";
                return RedirectToAction(nameof(ManageCategories));
            }

            var sourceCategory = await _context.Categories
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.CategoryId == sourceId);

            var targetCategory = await _context.Categories.FindAsync(targetId);

            if (sourceCategory == null || targetCategory == null)
            {
                TempData["ErrorMessage"] = "Category not found.";
                return RedirectToAction(nameof(ManageCategories));
            }

            // Move all items from source to target category
            foreach (var item in sourceCategory.Items)
            {
                item.CategoryId = targetId;
            }

            // Delete source category
            _context.Categories.Remove(sourceCategory);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Category '{sourceCategory.CategoryName}' merged into '{targetCategory.CategoryName}'");
            TempData["SuccessMessage"] = $"Category '{sourceCategory.CategoryName}' merged into '{targetCategory.CategoryName}' successfully.";

            return RedirectToAction(nameof(ManageCategories));
        }
    }
}
