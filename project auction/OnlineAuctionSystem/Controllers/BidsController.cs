using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// BidsController handles placing bids on items
    /// Validates bid rules and prevents sellers from bidding on their own items
    /// </summary>
    [Authorize] // Must be logged in to bid
    public class BidsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<BidsController> _logger;

        public BidsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<BidsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // POST: /Bids/PlaceBid
        // Place a bid on an item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceBid(int itemId, decimal bidAmount)
        {
            // Get current user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get item with bids
            var item = await _context.Items
                .Include(i => i.Bids)
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            if (item == null)
            {
                TempData["ErrorMessage"] = "Item not found.";
                return RedirectToAction("Index", "Home");
            }

            // Validation 1: Check if auction is active
            if (item.BidStatus != "A" || item.BidEndDate <= DateTime.Now)
            {
                TempData["ErrorMessage"] = "This auction has ended.";
                return RedirectToAction("Details", "Items", new { id = itemId });
            }

            // Validation 2: Seller cannot bid on their own item
            if (item.SellerId == user.Id)
            {
                TempData["ErrorMessage"] = "You cannot bid on your own item.";
                return RedirectToAction("Details", "Items", new { id = itemId });
            }

            // Get current highest bid
            var highestBid = item.Bids.OrderByDescending(b => b.BidAmount).FirstOrDefault();
            var minimumBidRequired = highestBid != null 
                ? highestBid.BidAmount + item.BidIncrement 
                : item.MinimumBid;

            // Validation 3: Bid must be high enough
            if (bidAmount < minimumBidRequired)
            {
                TempData["ErrorMessage"] = $"Bid must be at least Rs. {minimumBidRequired:N2}. Current highest bid is Rs. {(highestBid?.BidAmount ?? 0):N2}.";
                return RedirectToAction("Details", "Items", new { id = itemId });
            }

            // Create and save bid
            var bid = new Bid
            {
                ItemId = itemId,
                UserId = user.Id,
                BidAmount = bidAmount,
                BidTime = DateTime.Now
            };

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"User {user.Email} placed bid of Rs. {bidAmount} on item {item.ItemTitle}");

            TempData["SuccessMessage"] = $"Bid placed successfully! Your bid: Rs. {bidAmount:N2}";
            return RedirectToAction("Details", "Items", new { id = itemId });
        }
    }
}
