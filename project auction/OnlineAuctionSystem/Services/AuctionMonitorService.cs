using Microsoft.EntityFrameworkCore;
using OnlineAuctionSystem.Data;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Services
{
    /// <summary>
    /// AuctionMonitorService runs in the background to monitor auction end dates
    /// When an auction expires, it:
    /// 1. Changes the item status to Inactive
    /// 2. Sends notifications to the seller and highest bidder
    /// </summary>
    public class AuctionMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AuctionMonitorService> _logger;

        // Check for expired auctions every 1 minute
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

        public AuctionMonitorService(
            IServiceProvider serviceProvider,
            ILogger<AuctionMonitorService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        /// <summary>
        /// This method runs continuously in the background
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Auction Monitor Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckExpiredAuctions();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while checking expired auctions");
                }

                // Wait before checking again
                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Auction Monitor Service stopped");
        }

        /// <summary>
        /// Check for auctions that have ended and process them
        /// </summary>
        private async Task CheckExpiredAuctions()
        {
            // Create a new scope to get database context
            // We need a scope because this is a background service
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Get current time
            var now = DateTime.Now;

            // Find all active items where auction has ended
            var expiredItems = await context.Items
                .Where(i => i.BidStatus == "A" && i.BidEndDate <= now)
                .Include(i => i.Bids)
                .ThenInclude(b => b.User)
                .Include(i => i.Seller)
                .ToListAsync();

            foreach (var item in expiredItems)
            {
                // Mark item as inactive
                item.BidStatus = "I";

                // Get the highest bid for this item
                var highestBid = item.Bids
                    .OrderByDescending(b => b.BidAmount)
                    .FirstOrDefault();

                // Create notification for seller
                var sellerNotification = new Notification
                {
                    UserId = item.SellerId,
                    Message = highestBid != null
                        ? $"Your auction for '{item.ItemTitle}' has ended. Winning bid: Rs. {highestBid.BidAmount:N2} by {highestBid.User?.Name}"
                        : $"Your auction for '{item.ItemTitle}' has ended with no bids.",
                    CreatedDate = DateTime.Now,
                    IsRead = false
                };
                context.Notifications.Add(sellerNotification);

                // Create notification for highest bidder (if exists)
                if (highestBid != null)
                {
                    var bidderNotification = new Notification
                    {
                        UserId = highestBid.UserId,
                        Message = $"Congratulations! You won the auction for '{item.ItemTitle}' with a bid of Rs. {highestBid.BidAmount:N2}",
                        CreatedDate = DateTime.Now,
                        IsRead = false
                    };
                    context.Notifications.Add(bidderNotification);
                }

                _logger.LogInformation($"Processed expired auction: {item.ItemTitle}");
            }

            // Save all changes to database
            if (expiredItems.Any())
            {
                await context.SaveChangesAsync();
                _logger.LogInformation($"Processed {expiredItems.Count} expired auctions");
            }
        }
    }
}
