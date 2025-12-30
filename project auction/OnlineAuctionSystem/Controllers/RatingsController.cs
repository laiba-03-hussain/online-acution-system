using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Controllers
{
    /// <summary>
    /// RatingsController manages the rating system
    /// Sellers can rate buyers after auction ends
    /// </summary>
    [Authorize] // Must be logged in
    public class RatingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RatingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Ratings/Create?itemId=5&userId=xyz
        // Show rating form (seller rates the winning bidder)
        [HttpGet]
        public async Task<IActionResult> Create(int itemId, string userId)
        {
            // Get item
            var item = await _context.Items
                .Include(i => i.Bids)
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            if (item == null)
            {
                return NotFound();
            }

            // Verify current user is the seller
            var currentUserId = _userManager.GetUserId(User);
            if (item.SellerId != currentUserId)
            {
                return Forbid();
            }

            // Get user to be rated
            var userToRate = await _userManager.FindByIdAsync(userId);
            if (userToRate == null)
            {
                return NotFound();
            }

            ViewBag.ItemTitle = item.ItemTitle;
            ViewBag.UserToRate = userToRate.Name;
            ViewBag.ItemId = itemId;
            ViewBag.UserId = userId;

            return View();
        }

        // POST: /Ratings/Create
        // Process rating
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int itemId, string ratedUserId, int ratingValue, string? comment)
        {
            // Get item
            var item = await _context.Items.FindAsync(itemId);
            if (item == null)
            {
                return NotFound();
            }

            // Verify current user is the seller
            var currentUserId = _userManager.GetUserId(User);
            if (item.SellerId != currentUserId)
            {
                return Forbid();
            }

            // Check if already rated
            var existingRating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.ItemId == itemId && r.RatedUserId == ratedUserId);

            if (existingRating != null)
            {
                TempData["ErrorMessage"] = "You have already rated this user for this item.";
                return RedirectToAction("Details", "Items", new { id = itemId });
            }

            // Create rating
            var rating = new Rating
            {
                ItemId = itemId,
                RatedUserId = ratedUserId,
                RaterUserId = currentUserId!,
                RatingValue = ratingValue,
                Comment = comment,
                RatingDate = DateTime.Now
            };

            _context.Ratings.Add(rating);

            // Update user's cumulative rating
            var ratedUser = await _userManager.FindByIdAsync(ratedUserId);
            if (ratedUser != null)
            {
                ratedUser.Rating += ratingValue;
                await _userManager.UpdateAsync(ratedUser);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Rating submitted successfully!";
            return RedirectToAction("Details", "Items", new { id = itemId });
        }

        // GET: /Ratings/UserRating/userId
        // View user's rating profile
        [HttpGet]
        public async Task<IActionResult> UserRating(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Get all ratings for this user
            var ratings = await _context.Ratings
                .Include(r => r.RaterUser)
                .Include(r => r.Item)
                .Where(r => r.RatedUserId == id)
                .OrderByDescending(r => r.RatingDate)
                .ToListAsync();

            ViewBag.UserName = user.Name;
            ViewBag.CumulativeRating = user.Rating;
            ViewBag.TotalRatings = ratings.Count;

            return View(ratings);
        }
    }
}
