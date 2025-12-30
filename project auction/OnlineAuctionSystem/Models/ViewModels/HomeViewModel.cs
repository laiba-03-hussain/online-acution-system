namespace OnlineAuctionSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the home page dashboard
    /// Shows categories with item counts and featured items
    /// </summary>
    public class HomeViewModel
    {
        // List of categories with their item counts
        public List<CategoryItemCount> Categories { get; set; } = new List<CategoryItemCount>();

        // Optional: Featured or recent items
        public List<Item> FeaturedItems { get; set; } = new List<Item>();

        // Search query (if any)
        public string? SearchQuery { get; set; }
    }

    /// <summary>
    /// Helper class to hold category and its item count
    /// </summary>
    public class CategoryItemCount
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }
}
