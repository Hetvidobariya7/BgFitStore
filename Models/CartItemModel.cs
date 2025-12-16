using System.ComponentModel.DataAnnotations;

namespace BgFitStore.Models
{
    public class CartItem
    {
        // Fields copied from Product for display purposes
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public string ImageUrl { get; set; }
        public string Color { get; set; }

        // Field for the cart-specific data
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        // Calculated property
        public int TotalPrice => Price * Quantity;
    }
}