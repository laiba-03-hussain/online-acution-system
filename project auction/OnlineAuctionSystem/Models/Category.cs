using System.ComponentModel.DataAnnotations;

namespace OnlineAuctionSystem.Models
{
    /// <summary>
    /// Category model represents different categories for auction items
    /// Examples: Electronics, Furniture, Books, Vehicles, etc.
    /// </summary>
    public class Category
    {
        // Primary Key - Auto-incremented by database
        [Key]
        public int CategoryId { get; set; }

        // Category name - Required and must be unique
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters")]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation Property
        // List of all items in this category
        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
