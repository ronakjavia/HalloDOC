
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult AdminDashboard()
        {
            return View();
        }
        public IActionResult MyProfile()
        {
            return View();
        }
        public IActionResult Provider()
        {
            return View();
        }
        public IActionResult ProviderLocation()
        {
            return View();
        }
        public IActionResult Partners()
        {
            return View();
        }
        public IActionResult Access()
        {
            return View();
        }
        public IActionResult Records()
        {
            return View();
        }
    }
}
