using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Access;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminAccessController : Controller
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IAccessRepository _accessRepository;

        public AdminAccessController(IAccessRepository accessRepository, HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
            _accessRepository = accessRepository;
        }

        public async Task<IActionResult> Access()
        {
            Access access = await _accessRepository.Access();

            return View(access);
        }

        public async Task<IActionResult> CreateAccess()
        {
            Access access = await _accessRepository.Access();

            return View(access);
        }

        public async Task<IActionResult> CreateAccessList(int accountType)
        {
            var menu = await _halloDocDbContext.Menus.Where(x => x.Accounttype == accountType).ToListAsync();

            return Json(menu);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccess(string checkBox, short accId, string name, int userid)
        {
            TempData["CreateAccess"] = "Access Created Successfully";
            return RedirectToAction("Access");
        }

        //[HttpGet]
        //public async Task<IActionResult> EditAccess(int id)
        //{
        //    CreateAccess createAccess = await _accessRepository.EditAccess(id);

        //    return View(createAccess);
        //}

        [HttpPost]
        public async Task<IActionResult> EditAccess(Access acc)
        {
            TempData["EditAccess"] = "Access Edited Successfully";
            return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
        }

        public async Task<IActionResult> DeleteAccess(int id)
        {
            TempData["DeleteAccess"] = "Access Deleted Successfully";
            return RedirectToAction("Access");
        }

        public async Task<IActionResult> AdminAccount()
        {
            Access access = await _accessRepository.Access();

            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> AdminAccount(AdminAccount data)
        {
            TempData["CreateAdminAccount"] = "Admin Account Created Successfully";
            return RedirectToAction("AdminDashboard");
        }

        public async Task<IActionResult> UserAccess()
        {
            Access access = await _accessRepository.Access();

            return View(access);
        }

        public async Task<IActionResult> EditUserAccess(int id)
        {
            Access access = await _accessRepository.Access();

            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserAccess(Access data)
        {
            TempData["EditUserAccess"] = "User Access Edited Successfully";
            return RedirectToAction("UserAccess");
        }
    }
}
