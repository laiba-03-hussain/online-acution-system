using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// ApplicationUser extends the default Identity User to add custom properties
    /// This represents a user in our auction system (both buyers and sellers)
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        // User's full name - Required field
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Cumulative rating score for the user
        // Used to track buyer/seller reputation
        // Default is 0, can be negative or positive
        public int Rating { get; set; } = 0;

        // Flag to indicate if user is blocked by admin
        public bool IsBlocked { get; set; } = false;

        // Navigation Properties
        // These create relationships between tables in the database

        // List of items this user is selling
        public virtual ICollection<Item> ItemsForSale { get; set; } = new List<Item>();

        // List of bids this user has placed
        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

        // List of notifications for this user
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        // Ratings given by this user (as a rater/seller)
        public virtual ICollection<Rating> RatingsGiven { get; set; } = new List<Rating>();

        // Ratings received by this user (as a rated buyer)
        public virtual ICollection<Rating> RatingsReceived { get; set; } = new List<Rating>();
    }
}
