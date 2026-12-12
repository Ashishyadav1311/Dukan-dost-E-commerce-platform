using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        // Frozen copy of the product at order time
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}