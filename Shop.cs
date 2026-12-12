namespace ECommerce.Web.Models
{
    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string WhatsAppNumber { get; set; } = string.Empty;
        public bool IsOpen { get; set; } = true;
        public bool IsApproved { get; set; } = false;

        public int OwnerUserId { get; set; }
        public User? Owner { get; set; }
        public string? OfferText { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();
        
    }
}
