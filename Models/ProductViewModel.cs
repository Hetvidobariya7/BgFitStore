namespace BgFitStore.Models
{
    // Represents a single activewear product in the store.
    public class Product
    {
        // Unique identifier for the product.
        public int Id { get; set; }

        // Full name of the product (e.g., "Fusion Tech Tee (M)").
        public string Name { get; set; }

        // Price of the product in rupees (int for simplicity, use decimal for production).
        public int Price { get; set; }

        // Placeholder URL for the product image.
        public string ImageUrl { get; set; }
    public string BackImageUrl { get; set; }

        // Main category: Men, Women, Kids.
        public string Category { get; set; }

        // Specific product type: Tee, Hoodie, Jogger, etc.
        public string Type { get; set; }

        // Flag to indicate if this is a new arrival.
        public bool IsNewArrival { get; set; }

        // The primary color of the product.
        public string Color { get; set; }
    }
}