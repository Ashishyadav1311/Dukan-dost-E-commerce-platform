using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels
{
    public class ShopViewModel
    {
        [Required(ErrorMessage = "Shop name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Area is required")]
        [StringLength(100)]
        public string Area { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10 digit mobile number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "WhatsApp number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10 digit WhatsApp number")]
        public string WhatsAppNumber { get; set; } = string.Empty;
    }
}