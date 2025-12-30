using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// Rating model allows sellers to rate buyers after an auction
    /// Helps build trust in the auction community
    /// </summary>
    public class Rating
    {
        // Primary Key - Auto-incremented by database
        [Key]
        public int RatingId { get; set; }

        // The item that was sold (for context)
        [Required]
        public int ItemId { get; set; }

        // The user being rated (usually the buyer)
        [Required]
        public string RatedUserId { get; set; } = string.Empty;

        // The user giving the rating (usually the seller)
        [Required]
        public string RaterUserId { get; set; } = string.Empty;

        // Rating value: -5 (very bad) to +5 (very good)
        [Required]
        [Range(-5, 5, ErrorMessage = "Rating must be between -5 and +5")]
        public int RatingValue { get; set; }

        // Optional comment about the rating
        [StringLength(500)]
        public string? Comment { get; set; }

        // When this rating was given
        [Required]
        public DateTime RatingDate { get; set; } = DateTime.Now;

        // Navigation Properties
        
        // The item this rating is about
        [ForeignKey("ItemId")]
        public virtual Item? Item { get; set; }

        // The user being rated
        [ForeignKey("RatedUserId")]
        public virtual ApplicationUser? RatedUser { get; set; }

        // The user giving the rating
        [ForeignKey("RaterUserId")]
        public virtual ApplicationUser? RaterUser { get; set; }
    }
}
