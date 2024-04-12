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
            List<decimal?> LatList = await db.Physicianlocations.Select(x => x.Latitude).ToListAsync();
            List<decimal?> LngList = await db.Physicianlocations.Select(x => x.Longtitude).ToListAsync();
            List<string?> PhyName = await db.Physicianlocations.Select(x => x.Physicianname).ToListAsync();

            var pl = new ProviderLocation()
            {
                Latitude = string.Join(", ", LatList),
                Longitude = string.Join(", ", LngList),
                PhysicianName = string.Join(", ", PhyName),
            };
            return View(pl);
        }

    }
}
