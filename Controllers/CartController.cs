using Microsoft.AspNetCore.Mvc;
using BgFitStore.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace BgFitStore.Controllers
{
    // Utility for managing the Cart in Session
    public static class SessionExtensions
    {
        private const string CartSessionKey = "Cart";

        public static List<CartItem> GetCart(this ISession session)
        {
            var cartJson = session.GetString(CartSessionKey);
            return cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);
        }

        public static void SetCart(this ISession session, List<CartItem> cart)
        {
            session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }

        public static int GetCartCount(this ISession session)
        {
            return session.GetCart().Sum(item => item.Quantity);
        }
    }

    public class CartController : Controller
    {
        // Mock data source (usually injected database context)
        private readonly List<Product> _allProducts = MockDataSource.GetProducts();

        // 1. Action to display the main cart view
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetCart();
            ViewData["Title"] = "Shopping Cart - BgFit";
            return View(cart);
        }

        // 2. Action to add a product to the cart (called by the 'Add to Cart' button)
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            // 1. Find the product details
            var product = _allProducts.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // 2. Get the current cart from the session
            var cart = HttpContext.Session.GetCart();
            var existingItem = cart.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                // 3. Update existing item quantity
                existingItem.Quantity += quantity;
            }
            else
            {
                // 4. Add new item
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Color = product.Color,
                    Quantity = quantity
                });
            }

            // 5. Save the updated cart back to the session
            HttpContext.Session.SetCart(cart);

            return Json(new { success = true, newCartCount = HttpContext.Session.GetCartCount() });
        }

        // =================================================================
        // NEW FUNCTION 1: Remove Item
        // =================================================================
     
        // CartController.cs (Add this method)

        [HttpPost]
        // CartController.cs 
        public IActionResult RemoveItem(int productId)
        {
            var cart = HttpContext.Session.GetCart();

            var itemToRemove = cart.FirstOrDefault(i => i.ProductId == productId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                HttpContext.Session.SetCart(cart); // Save updated cart
            }

            // Return updated count and success status
            return Json(new
            {
                success = true,
                newCartCount = HttpContext.Session.GetCartCount(),
                // IMPORTANT: Tell the frontend the URL to redirect/refresh to
                redirectUrl = Url.Action("Index", "Cart")
            });
        }
        // =================================================================
        // CHECKOUT ACTIONS (From previous steps)
        // =================================================================
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            var subtotal = cart.Sum(item => item.TotalPrice);
            var shippingFee = subtotal > 5000 ? 0 : 200;
            var total = subtotal + shippingFee;

            var viewModel = new CheckoutViewModel
            {
                Items = cart,
                OrderTotal = total
            };

            ViewData["Title"] = "Checkout - Delivery Details";
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessOrder(CheckoutViewModel model)
        {
            // Re-fetch cart items and recalculate totals for security/validation
            model.Items = HttpContext.Session.GetCart();
            model.OrderTotal = model.Items.Sum(i => i.TotalPrice) + (model.Items.Sum(i => i.TotalPrice) > 5000 ? 0 : 200);

            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            // --- Payment Gateway Integration Placeholder ---
            // In a real application, you would initialize payment here.

            // On successful order/payment:
            HttpContext.Session.SetCart(new List<CartItem>()); // Clear the cart

            return RedirectToAction("OrderConfirmation");
        }

        public IActionResult OrderConfirmation()
        {
            ViewData["Title"] = "Order Confirmed!";
            return View();
        }
    }
    
}
