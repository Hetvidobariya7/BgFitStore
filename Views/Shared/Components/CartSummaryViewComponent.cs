using Microsoft.AspNetCore.Mvc;
using BgFitStore.Controllers; // To access SessionExtensions

namespace BgFitStore.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            int cartCount = HttpContext.Session.GetCartCount();
            return View("Default", cartCount);
        }
    }
}