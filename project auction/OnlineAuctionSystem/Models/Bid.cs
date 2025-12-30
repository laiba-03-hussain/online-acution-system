using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// Bid model represents a bid placed by a user on an item
    /// Tracks bidding history for each item
    /// </summary>
    public class Bid
    {
        // Primary Key - Auto-incremented by database
        [Key]
        public int BidId { get; set; }

        // The item being bid on
        [Required]
        public int ItemId { get; set; }

        // The user placing the bid
        [Required]
        public string UserId { get; set; } = string.Empty;

        // The bid amount in currency
        [Required(ErrorMessage = "Bid amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Bid amount must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BidAmount { get; set; }

        // When this bid was placed
        [Required]
        public DateTime BidTime { get; set; } = DateTime.Now;

        // Navigation Properties
        
        // The item object this bid is for
        [ForeignKey("ItemId")]
        public virtual Item? Item { get; set; }

        // The user who placed this bid
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }
}
