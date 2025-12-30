using System.ComponentModel.DataAnnotations;

namespace OnlineAuctionSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for editing an existing item
    /// Only allows updating certain fields (not title or minimum bid)
    /// </summary>
    public class EditItemViewModel
    {
        public int ItemId { get; set; }

        // Display only (not editable)
        public string ItemTitle { get; set; } = string.Empty;

        [StringLength(4000)]
        [Display(Name = "Item Description")]
        public string ItemDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bid increment is required")]
        [Range(0.01, double.MaxValue)]
        [Display(Name = "Bid Increment (Rs.)")]
        public decimal BidIncrement { get; set; }

        // Current file paths
        public string? CurrentImagePath { get; set; }
        public string? CurrentDocumentPath { get; set; }

        // New file uploads (optional)
        [Display(Name = "New Item Image")]
        public IFormFile? NewImageFile { get; set; }

        [Display(Name = "New Specification Document")]
        public IFormFile? NewDocumentFile { get; set; }
    }
}
