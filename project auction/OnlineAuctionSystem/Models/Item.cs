using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// Item model represents an item being auctioned
    /// Contains all details about the item, pricing, and auction timing
    /// </summary>
    public class Item
    {
        // Primary Key - Auto-incremented by database
        [Key]
        public int ItemId { get; set; }

        // Item title - Must be unique and between 1-100 characters
        [Required(ErrorMessage = "Item title is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 100 characters")]
        public string ItemTitle { get; set; } = string.Empty;

        // Detailed description of the item
        [StringLength(4000, ErrorMessage = "Description cannot exceed 4000 characters")]
        public string ItemDescription { get; set; } = string.Empty;

        // Path to the uploaded image file
        public string? ImagePath { get; set; }

        // Path to the uploaded document (specifications, certificates, etc.)
        public string? DocumentPath { get; set; }

        // Bid Status: 'A' for Active, 'I' for Inactive
        // Active means auction is ongoing, Inactive means auction has ended
        [Required]
        [StringLength(1)]
        public string BidStatus { get; set; } = "A"; // Default to Active

        // When the auction started
        [Required]
        public DateTime BidStartDate { get; set; } = DateTime.Now;

        // When the auction will end
        [Required(ErrorMessage = "Auction end date is required")]
        public DateTime BidEndDate { get; set; }

        // The minimum amount to increase a bid
        // For example, if BidIncrement is 100, each new bid must be at least 100 more than the previous
        [Required(ErrorMessage = "Bid increment is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Bid increment must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BidIncrement { get; set; }

        // The starting/minimum bid price
        [Required(ErrorMessage = "Minimum bid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Minimum bid must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MinimumBid { get; set; }

        // Foreign Keys
        
        // Category this item belongs to
        [Required]
        public int CategoryId { get; set; }

        // User who is selling this item
        [Required]
        public string SellerId { get; set; } = string.Empty;

        // Navigation Properties
        
        // The category object this item belongs to
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        // The seller (user) who posted this item
        [ForeignKey("SellerId")]
        public virtual ApplicationUser? Seller { get; set; }

        // List of all bids placed on this item
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

        // Ratings associated with this item (after auction ends)
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}
