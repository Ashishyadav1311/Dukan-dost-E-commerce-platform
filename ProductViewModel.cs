using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 100000, ErrorMessage = "Enter a price between 0.01 and 100000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Unit is required (for example 1 kg, 500 g, 1 packet)")]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        public bool InStock { get; set; } = true;

        [Required(ErrorMessage = "Please choose a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
    }
}