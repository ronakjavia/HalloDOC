using DataAccessLayer.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminProviderLocationController : Controller
    {
        private readonly HalloDocDbContext db;

        public AdminProviderLocationController(HalloDocDbContext db)
        {
            this.db = db;
        }

        public async Task<IActionResult> ProviderLocation()
        {
            return View();
        }
    }
}
