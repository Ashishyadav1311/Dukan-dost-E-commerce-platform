namespace ECommerce.Web.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; } = string.Empty;
        public bool InStock { get; set; } = true;
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int ShopId { get; set; }
        public Shop? Shop { get; set; }
    }
}