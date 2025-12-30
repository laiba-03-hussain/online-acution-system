using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// Notification model stores messages for users
    /// Used to notify sellers and buyers when auctions end
    /// </summary>
    public class Notification
    {
        // Primary Key - Auto-incremented by database
        [Key]
        public int NotificationId { get; set; }

        // The user who will receive this notification
        [Required]
        public string UserId { get; set; } = string.Empty;

        // The notification message content
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        // Whether the user has read this notification
        public bool IsRead { get; set; } = false;

        // When this notification was created
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Property
        
        // The user this notification is for
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }
}
