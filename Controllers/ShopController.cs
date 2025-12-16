using Microsoft.AspNetCore.Mvc;
using BgFitStore.Models;
using System.Collections.Generic;
using System.Linq;

namespace BgFitStore.Controllers
{
    // Handles all product listing, filtering, and catalog logic.
    public class ShopController : Controller
    {
        // Mock data source (usually replaced by a database context).
        private readonly List<Product> _allProducts = MockDataSource.GetProducts();

        // Action for the main Shop/Catalog view.
        public IActionResult Index(string category = "all", string type = "all")
        {
            // Title for the view
            ViewData["Title"] = "Shop All Products - BgFit";
            
            var normalizedCategory = category?.ToLowerInvariant() ?? "all";
            var normalizedType = type?.ToLowerInvariant() ?? "all";

            var filteredProducts = _allProducts.Where(p => 
                (normalizedCategory == "all" || p.Category.ToLowerInvariant() == normalizedCategory) &&
                (normalizedType == "all" || p.Type.ToLowerInvariant() == normalizedType)
            ).ToList();

            // Pass the filtered product list to the View
            return View(filteredProducts);
        }

        // Action to view a single product detail (future functionality).
        public IActionResult Details(int id)
        {
            var product = _allProducts.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
    

    // --- MOCK DATA FOR DEMONSTRATION PURPOSES (UPDATED) ---
    public static class MockDataSource
    {
        public static List<Product> GetProducts()
        {
            // Image URLs are unique, and BackImageUrl is now included
            return new List<Product>
            {
                // MEN'S CATEGORY (10 PRODUCTS)
                new Product { Id = 101, Name = "Fusion Tech Tee (M)", Price = 999, Category = "Men", Type = "Tee", IsNewArrival = true, Color = "Forest Green", 
                    ImageUrl = "/images/BgFit  (1).jpeg", 
                    BackImageUrl = "/images/BgFit  (2).jpeg" },
                new Product { Id = 102, Name = "Stealth Joggers (M)", Price = 1799, Category = "Men", Type = "Jogger", IsNewArrival = true, Color = "Deep Grey", 
                    ImageUrl = "/images/BgFit  (3).jpeg", 
                    BackImageUrl = "/images/BgFit  (4).jpeg" },
                new Product { Id = 103, Name = "Urban Lifestyle Hoodie (M)", Price = 2499, Category = "Men", Type = "Hoodie", IsNewArrival = false, Color = "Sun Yellow", 
                    ImageUrl = "/images/BgFit  (5).jpeg",
                    BackImageUrl = "/images/BgFit  (6).jpeg" },
                new Product { Id = 104, Name = "All-Day Shorts 7\" (M)", Price = 899, Category = "Men", Type = "Short", IsNewArrival = false, Color = "Crimson Red", 
                    ImageUrl = "/images/BgFit  (7).jpeg", 
                    BackImageUrl = "/images/BgFit  (8).jpeg" },
                new Product { Id = 105, Name = "Cooling Polo Shirt (M)", Price = 1199, Category = "Men", Type = "Tee", IsNewArrival = true, Color = "Ocean Blue", 
                    ImageUrl = "/images/BgFit  (9).jpeg", 
                    BackImageUrl = "/images/BgFit  (10).jpeg" },
                new Product { Id = 106, Name ="Storm Shield Jacket (M)", Price=3499, Category="Men", Type="Jacket", IsNewArrival=false, Color="Charcoal Black", 
                    ImageUrl="/images/BgFit  (11).jpeg", 
                    BackImageUrl="/images/BgFit  (12).jpeg" },
                new Product { Id = 107, Name = "Gym Performance Tank (M)", Price = 699, Category = "Men", Type = "Tee", IsNewArrival = false, Color = "Silver Grey", 
                    ImageUrl = "/images/BgFit  (13).jpeg", 
                    BackImageUrl = "/images/BgFit  (14).jpeg" },
                new Product { Id = 108, Name = "Knit Training Pants (M)", Price = 1999, Category = "Men", Type = "Jogger", IsNewArrival = true, Color = "Maroon", 
                    ImageUrl = "/images/BgFit  (15).jpeg", 
                    BackImageUrl = "/images/BgFit  (16).jpeg" },
                new Product { Id = 109, Name = "Essential Cap (M)", Price = 499, Category = "Men", Type = "Accessory", IsNewArrival = false, Color = "BgFit Teal", 
                    ImageUrl = "/images/BgFit  (17).jpeg", 
                    BackImageUrl = "/images/BgFit  (18).jpeg" },
                new Product { Id = 110, Name = "Hybrid Cargo Shorts (M)", Price = 1099, Category = "Men", Type = "Short", IsNewArrival = false, Color = "Olive Green", 
                    ImageUrl = "/images/BgFit  (19).jpeg", 
                    BackImageUrl = "/images/BgFit  (20).jpeg" },
                
                // WOMEN'S CATEGORY (10 PRODUCTS)
                new Product { Id = 201, Name = "Aura Seamless Leggings (W)", Price = 1499, Category = "Women", Type = "Legging", IsNewArrival = true, Color = "Violet", 
                    ImageUrl = "/images/BgFit  (1).jpeg", 
                    BackImageUrl = "/images/BgFit  (2).jpeg" },
                new Product { Id = 202, Name = "Swift Run Tank Top (W)", Price = 799, Category = "Women", Type = "Tee", IsNewArrival = false, Color = "Cloud White", 
                    ImageUrl = "/images/BgFit  (3).jpeg", 
                    BackImageUrl = "/images/BgFit  (4).jpeg" },
                new Product { Id = 203, Name = "Zen Zip-Up Jacket (W)", Price = 3199, Category = "Women", Type = "Jacket", IsNewArrival = true, Color = "Charcoal",
                    ImageUrl = "/images/BgFit  (5).jpeg", 
                    BackImageUrl = "/images/BgFit  (6).jpeg" },
                new Product { Id = 204, Name = "Power Joggers V2 (W)", Price = 1899, Category = "Women", Type = "Jogger", IsNewArrival = false, Color = "Royal Blue", 
                    ImageUrl = "/images/BgFit  (7).jpeg", 
                    BackImageUrl = "/images/BgFit  (8).jpeg" },
                new Product { Id = 205, Name = "Sculpt Sports Bra (W)", Price = 999, Category = "Women", Type = "Accessory", IsNewArrival = true, Color = "Pink", 
                    ImageUrl = "/images/BgFit  (9).jpeg", 
                    BackImageUrl = "/images/BgFit  (10).jpeg" },
                new Product { Id = 206, Name = "Flowy Crop Hoodie (W)", Price = 2199, Category="Women", Type="Hoodie", IsNewArrival=false, Color="Coral", 
                    ImageUrl="/images/BgFit  (12).jpeg", 
                    BackImageUrl="/images/BgFit  (13).jpeg" },
                new Product { Id = 207, Name = "High-Waist Shorts (W)", Price = 849, Category = "Women", Type = "Short", IsNewArrival = true, Color = "Mustard", 
                    ImageUrl = "/images/BgFit  (14).jpeg", 
                    BackImageUrl = "/images/BgFit  (15).jpeg" },
                new Product { Id = 208, Name = "Lightweight Run Tee (W)", Price = 749, Category = "Women", Type = "Tee", IsNewArrival = false, Color = "Lime Green", 
                    ImageUrl = "/images/BgFit  (16).jpeg", 
                    BackImageUrl = "/images/BgFit  (17).jpeg" },
                new Product { Id = 209, Name = "Studio Headband (W)", Price = 399, Category = "Women", Type = "Accessory", IsNewArrival = false, Color = "Black", 
                    ImageUrl = "/images/BgFit  (18).jpeg", 
                    BackImageUrl = "/images/BgFit  (19).jpeg" },
                new Product { Id = 210, Name = "Relaxed Fit Sweatpants (W)", Price = 1699, Category="Women", Type="Jogger", IsNewArrival=true, Color="Plum", 
                    ImageUrl="/images/BgFit  (20).jpeg", 
                    BackImageUrl="/images/BgFit  (21).jpeg" },
                
                // UNISEX CATEGORY (10 PRODUCTS)
                new Product { Id = 301, Name = "Explorer Graphic Tee (K)", Price = 499, Category = "Unisex", Type = "Tee", IsNewArrival = false, Color = "Red", 
                    ImageUrl = "/images/BgFit  (1).jpeg", 
                    BackImageUrl = "/images/BgFit  (2).jpeg" },
                new Product { Id = 302, Name = "Playtime Zip Hoodie (K)", Price = 999, Category = "Unisex", Type = "Hoodie", IsNewArrival = true, Color = "Orange", 
                    ImageUrl = "/images/BgFit  (3).jpeg", 
                    BackImageUrl = "/images/BgFit  (4).jpeg" },
                new Product { Id = 303, Name = "Adventure Joggers (K)", Price = 799, Category = "Unisex", Type = "Jogger", IsNewArrival = false, Color = "Amber", 
                    ImageUrl = "/images/BgFit  (5).jpeg", 
                    BackImageUrl = "/images/BgFit  (6).jpeg" },
                new Product { Id = 304, Name = "Mesh Game Shorts (K)", Price = 549, Category = "Unisex", Type = "Short", IsNewArrival = true, Color = "Indigo", 
                    ImageUrl = "/images/BgFit  (7).jpeg", 
                    BackImageUrl = "/images/BgFit  (8).jpeg" },
                new Product { Id = 305, Name = "Star Jumper Tee (K)", Price = 459, Category="Unisex", Type="Tee", IsNewArrival=false, Color="Cyan", 
                    ImageUrl="/images/BgFit  (9).jpeg", 
                    BackImageUrl="/images/BgFit  (10).jpeg" },
                new Product { Id = 306, Name ="Light Puffer Jacket (K)", Price=1899, Category="Unisex", Type="Jacket", IsNewArrival=false, Color="Sky Blue", 
                    ImageUrl="/images/BgFit  (11).jpeg", 
                    BackImageUrl="/images/BgFit  (12).jpeg" },
                new Product { Id = 307, Name = "Everyday Basic Tee (K)", Price = 399, Category = "Unisex", Type = "Tee", IsNewArrival = true, Color = "Emerald", 
                    ImageUrl = "/images/BgFit  (13).jpeg", 
                    BackImageUrl = "/images/BgFit  (14).jpeg" },
                new Product { Id = 308, Name = "Fleece Jogger Set (K)", Price = 1199, Category = "Unisex", Type = "Jogger", IsNewArrival = false, Color = "Fuchsia", 
                    ImageUrl = "/images/BgFit  (15).jpeg", 
                    BackImageUrl = "/images/BgFit  (16).jpeg" },
                new Product { Id = 309, Name = "Water Bottle (K)", Price = 299, Category = "Unisex", Type = "Accessory", IsNewArrival = false, Color = "Purple", 
                    ImageUrl = "/images/BgFit  (17).jpeg", 
                    BackImageUrl = "/images/BgFit  (18).jpeg" },
                new Product { Id = 310, Name = "Quick Dry Shorts (K)", Price = 649, Category="Unisex", Type="Short", IsNewArrival=true, Color="Red", 
                    ImageUrl="/images/BgFit  (19).jpeg", 
                    BackImageUrl="/images/BgFit  (20).jpeg" }
            };
            
        }
    }
}