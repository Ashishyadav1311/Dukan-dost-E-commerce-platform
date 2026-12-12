using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels
{
    public class OfferViewModel
    {
        [StringLength(100, ErrorMessage = "Offer can be at most 100 characters")]
        [Display(Name = "Offer text (leave empty to remove the offer)")]
        public string? OfferText { get; set; }
    }
}