using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models;
using OnlineAuctionSystem.Models.ViewModels;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// ItemsController manages auction items
    /// Create (Sell), Edit, Details, Delete functionality
    /// </summary>
    [Authorize] // All actions require login
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment webHostEnvironment,
            ILogger<ItemsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: /Items/Create
        // Show form to sell a new item
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Pass categories to view for dropdown
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View();
        }

        // POST: /Items/Create
        // Process the sell item form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SellItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Get current user
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Check if title already exists
                var existingItem = await _context.Items
                    .FirstOrDefaultAsync(i => i.ItemTitle == model.ItemTitle);
                if (existingItem != null)
                {
                    ModelState.AddModelError("ItemTitle", "An item with this title already exists.");
                    ViewBag.Categories = await _context.Categories.ToListAsync();
                    return View(model);
                }

                // Create new item
                var item = new Item
                {
                    ItemTitle = model.ItemTitle,
                    ItemDescription = model.ItemDescription,
                    CategoryId = model.CategoryId,
                    MinimumBid = model.MinimumBid,
                    BidIncrement = model.BidIncrement,
                    BidStartDate = DateTime.Now,
                    BidEndDate = model.BidEndDate,
                    BidStatus = "A", // Active
                    SellerId = user.Id
                };

                // Handle image upload
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    item.ImagePath = await SaveFile(model.ImageFile, "images");
                }

                // Handle document upload
                if (model.DocumentFile != null && model.DocumentFile.Length > 0)
                {
                    item.DocumentPath = await SaveFile(model.DocumentFile, "documents");
                }

                // Save to database
                _context.Items.Add(item);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Item listed successfully!";
                return RedirectToAction("Details", new { id = item.ItemId });
            }

            // If validation failed, reload form
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(model);
        }

        // GET: /Items/Details/5
        // Show full details of an item with bidding functionality
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // Get item with all related data
            var item = await _context.Items
                .Include(i => i.Category)
                .Include(i => i.Seller)
                .Include(i => i.Bids)
                    .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(i => i.ItemId == id);

            if (item == null)
            {
                return NotFound();
            }

            // Get current user
            var currentUserId = _userManager.GetUserId(User);

            // Get highest bid
            var highestBid = item.Bids.OrderByDescending(b => b.BidAmount).FirstOrDefault();

            // Create view model
            var viewModel = new ItemDetailsViewModel
            {
                Item = item,
                SellerName = item.Seller?.Name ?? "Unknown",
                SellerRating = item.Seller?.Rating ?? 0,
                CurrentHighestBid = highestBid?.BidAmount,
                HighestBidderName = highestBid?.User?.Name,
                TotalBids = item.Bids.Count,
                IsOwner = item.SellerId == currentUserId,
                IsAuctionActive = item.BidStatus == "A" && item.BidEndDate > DateTime.Now,
                CanBid = item.BidStatus == "A" && 
                         item.BidEndDate > DateTime.Now && 
                         item.SellerId != currentUserId
            };

            return View(viewModel);
        }

        // GET: /Items/Edit/5
        // Show edit form (only for item owner)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            // Check if user is the owner
            var currentUserId = _userManager.GetUserId(User);
            if (item.SellerId != currentUserId)
            {
                return Forbid();
            }

            // Create edit view model
            var viewModel = new EditItemViewModel
            {
                ItemId = item.ItemId,
                ItemTitle = item.ItemTitle,
                ItemDescription = item.ItemDescription,
                BidIncrement = item.BidIncrement,
                CurrentImagePath = item.ImagePath,
                CurrentDocumentPath = item.DocumentPath
            };

            return View(viewModel);
        }

        // POST: /Items/Edit/5
        // Process edit form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditItemViewModel model)
        {
            if (id != model.ItemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null)
                {
                    return NotFound();
                }

                // Verify ownership
                var currentUserId = _userManager.GetUserId(User);
                if (item.SellerId != currentUserId)
                {
                    return Forbid();
                }

                // Update allowed fields
                item.ItemDescription = model.ItemDescription;
                item.BidIncrement = model.BidIncrement;

                // Handle new image upload
                if (model.NewImageFile != null && model.NewImageFile.Length > 0)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(item.ImagePath))
                    {
                        DeleteFile(item.ImagePath);
                    }
                    item.ImagePath = await SaveFile(model.NewImageFile, "images");
                }

                // Handle new document upload
                if (model.NewDocumentFile != null && model.NewDocumentFile.Length > 0)
                {
                    // Delete old document if exists
                    if (!string.IsNullOrEmpty(item.DocumentPath))
                    {
                        DeleteFile(item.DocumentPath);
                    }
                    item.DocumentPath = await SaveFile(model.NewDocumentFile, "documents");
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Item updated successfully!";
                return RedirectToAction("Details", new { id = item.ItemId });
            }

            return View(model);
        }

        // GET: /Items/BidHistory/5
        // Show bid history for an item
        [HttpGet]
        public async Task<IActionResult> BidHistory(int id)
        {
            var item = await _context.Items
                .Include(i => i.Bids)
                    .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(i => i.ItemId == id);

            if (item == null)
            {
                return NotFound();
            }

            ViewBag.ItemTitle = item.ItemTitle;
            var bids = item.Bids.OrderByDescending(b => b.BidAmount).ToList();
            return View(bids);
        }

        // Helper method to save uploaded files
        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            // Generate unique filename
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", folder);
            var filePath = Path.Combine(uploadPath, fileName);

            // Ensure directory exists
            Directory.CreateDirectory(uploadPath);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative path
            return $"/uploads/{folder}/{fileName}";
        }

        // Helper method to delete files
        private void DeleteFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
