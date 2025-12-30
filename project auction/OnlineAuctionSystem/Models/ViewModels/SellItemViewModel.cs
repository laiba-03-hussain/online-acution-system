using System.ComponentModel.DataAnnotations;

namespace OnlineAuctionSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating/selling a new item
    /// Includes properties for form input and file uploads
    /// </summary>
    public class SellItemViewModel
    {
        [Required(ErrorMessage = "Item title is required")]
        [StringLength(100, MinimumLength = 1)]
        [Display(Name = "Item Title")]
        public string ItemTitle { get; set; } = string.Empty;

        [StringLength(4000)]
        [Display(Name = "Item Description")]
        public string ItemDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Minimum bid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Minimum bid must be greater than 0")]
        [Display(Name = "Minimum Bid (Rs.)")]
        public decimal MinimumBid { get; set; }

        [Required(ErrorMessage = "Bid increment is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Bid increment must be greater than 0")]
        [Display(Name = "Bid Increment (Rs.)")]
        public decimal BidIncrement { get; set; }

        [Required(ErrorMessage = "Auction end date is required")]
        [Display(Name = "Auction End Date")]
        public DateTime BidEndDate { get; set; }

        // File upload properties
        [Display(Name = "Item Image")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Specification Document (PDF/DOC)")]
        public IFormFile? DocumentFile { get; set; }
    }
}
