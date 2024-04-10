using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
