using Microsoft.AspNetCore.Mvc;
using BgFitStore.Models;
using BgFitStore.Extensions; // <-- This import is now crucial
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Collections.Generic;
// System.Text.Json is not needed here if it's only used in the Extension file

namespace BgFitStore.Controllers
{
    public class AccountController : Controller
    {
        // =================================================================
        // MOCK DATA STORE (Replace with a database in production)
        // =================================================================
        // In a real app, this would be a database context.
        private static List<User> _mockUsers = new List<User>
        {
            // A simple mock user for testing: user@example.com / Password123
            new User { Id = 1, Email = "test@bgfit.com", HashedPassword = "Password123", FullName = "Test User" }
        };

        // UserSessionKey is now private within SessionExtensions

        // =================================================================
        // 1. REGISTER (SIGN UP) ACTIONS
        // =================================================================

        // GET: /Account/Register
        public IActionResult Register()
        {
            // ERROR FIX: GetCurrentUser is now correctly called from the extension method
            if (HttpContext.Session.GetCurrentUser() != null)
            {
                return RedirectToAction("Index", "Home"); // Already logged in
            }
            ViewData["Title"] = "Sign Up - BgFit";
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (_mockUsers.Any(u => u.Email.Equals(model.Email, System.StringComparison.OrdinalIgnoreCase)))
                {
                    ModelState.AddModelError("Email", "An account with this email already exists.");
                    ViewData["Title"] = "Sign Up - BgFit";
                    return View(model);
                }

                // Create new user (Simulated)
                var newUser = new User
                {
                    Id = _mockUsers.Any() ? _mockUsers.Max(u => u.Id) + 1 : 1,
                    Email = model.Email,
                    HashedPassword = model.Password, // WARNING: NEVER store plain text passwords! Use hashing (e.g., Argon2, Scrypt)
                    FullName = model.FullName
                };

                _mockUsers.Add(newUser);

                // Log the user in immediately after registration (Optional)
                // ERROR FIX: SetCurrentUser is now correctly called from the extension method
                HttpContext.Session.SetCurrentUser(newUser);
                
                // Redirect to Home or a success page
                return RedirectToAction("Index", "Home");
            }
            
            // If we got this far, something failed, re-display form
            ViewData["Title"] = "Sign Up - BgFit";
            return View(model);
        }


        // =================================================================
        // 2. LOGIN ACTIONS
        // =================================================================

        // GET: /Account/Login
        public IActionResult Login()
        {
            // ERROR FIX: GetCurrentUser is now correctly called from the extension method
            if (HttpContext.Session.GetCurrentUser() != null)
            {
                return RedirectToAction("Index", "Home"); // Already logged in
            }
            ViewData["Title"] = "Login - BgFit";
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Find user and validate password (Simulated)
                var user = _mockUsers.FirstOrDefault(u => 
                    u.Email.Equals(model.Email, System.StringComparison.OrdinalIgnoreCase) && 
                    u.HashedPassword == model.Password); // WARNING: Simplistic password check

                if (user != null)
                {
                    // Authentication successful. Store user data in session.
                    // ERROR FIX: SetCurrentUser is now correctly called from the extension method
                    HttpContext.Session.SetCurrentUser(user);
                    
                    // Redirect to Home or a previously requested page
                    return RedirectToAction("Index", "Home");
                }
                
                // Authentication failed
                ModelState.AddModelError(string.Empty, "Invalid login attempt. Check your email and password.");
            }
            
            // If we got this far, something failed, re-display form
            ViewData["Title"] = "Login - BgFit";
            return View(model);
        }

        // =================================================================
        // 3. LOGOUT ACTION
        // =================================================================

        // POST or GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clear all session data, including the authenticated user
            return RedirectToAction("Index", "Home");
        }
    }
}