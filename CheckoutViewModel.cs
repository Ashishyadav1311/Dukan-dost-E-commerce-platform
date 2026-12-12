using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Delivery address is required")]
        [StringLength(300)]
        [Display(Name = "Delivery address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10 digit mobile number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Note for the shop (optional)")]
        public string? Note { get; set; }
    }
}