namespace OnlineAuctionSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for displaying item details along with bidding information
    /// Combines data from Item, Bid, and User models
    /// </summary>
    public class ItemDetailsViewModel
    {
        // Item information
        public Item Item { get; set; } = new Item();

        // Seller information
        public string SellerName { get; set; } = string.Empty;
        public int SellerRating { get; set; }

        // Bidding information
        public decimal? CurrentHighestBid { get; set; }
        public string? HighestBidderName { get; set; }
        public int TotalBids { get; set; }

        // User context
        public bool IsOwner { get; set; }
        public bool CanBid { get; set; }
        public bool IsAuctionActive { get; set; }

        // For placing new bid
        public decimal? NewBidAmount { get; set; }
    }
}
