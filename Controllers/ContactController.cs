using Microsoft.AspNetCore.Mvc;

namespace BgFitStore.Controllers
{
    // Handles the Contact Us page and form submission logic.
    public class ContactController : Controller
    {
        // Action for the Contact/Index view (displays the form).
        public IActionResult Index()
        {
            ViewData["Title"] = "Contact Us - BgFit Support";
            return View();
        }

        // Action to handle the POST request from the contact form.
        // In a real application, this would use a ContactViewModel and save data/send email.
        [HttpPost]
        [ValidateAntiForgeryToken] // Security feature in ASP.NET MVC
        public IActionResult SubmitMessage(string name, string email, string message)
        {
            // --- PLAN LEVEL CODE ---
            // 1. Validate the incoming data (e.g., check for empty fields, valid email format).
            // 2. If valid, send the email using a service (e.g., SendGrid, MailKit).
            // 3. Log the message to a database (e.g., SQL Server, Azure Table Storage).
            
            // For now, we redirect back to the Contact page with a success message.
            TempData["MessageSuccess"] = $"Thank you, {name}! Your message has been received and we will respond to {email} shortly.";
            return RedirectToAction("Index");
        }
    }
}