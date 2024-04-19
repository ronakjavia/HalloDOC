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

        [HttpGet]
        public async Task<IActionResult> Access()
        {
            Access access = await _accessRepository.Access();
            return View(access);
        }

        [HttpGet]
        public async Task<IActionResult> CreateAccess()
        {
            Access access = await _accessRepository.CreateAccess();
            return View(access);
        }

        [HttpPost]
        public IActionResult CreateAccessList(int accountType)
        {
            var menu = _accessRepository.CreateAccessList(accountType);
            
            return Json(menu);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccess(string checkBox, short accId, string name, int userid)
        {
            if (name != null)
            {
                TempData["CreateAccess"] = "Access Created Successfully";
                return RedirectToAction("Access");
            }
            else
            {
                TempData["CreateAccessFailed"] = "Failed to Created Access";
                return RedirectToAction("Access");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditAccess(int id)
        {
            Access access = await _accessRepository.EditAccess(id);
            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> EditAccess(Access acc)
        {
            if (acc.CreateAccess.Name != null)
            {
                await _accessRepository.EditAccess(acc);

                TempData["EditAccess"] = "Access Edited Successfully";
                return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
            }
            else
            {
                TempData["EditAccessFailed"] = "Failed to Edited Access";
                return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccess(int id)
        {
            if (id != null)
            {
                await _accessRepository.DeleteAccess(id);

                TempData["DeleteAccess"] = "Access Deleted Successfully";
                return RedirectToAction("Access");
            }
            else
            {
                TempData["DeleteAccessFailed"] = "Failed to Delete Access";
                return RedirectToAction("Access");
            }
        }

        [HttpGet]
        public async Task<IActionResult> AdminAccount()
        {
            Access access = await _accessRepository.AdminAccount();
            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> AdminAccount(AdminAccount data)
        {
            if (data.UserName != null)
            {
                await _accessRepository.AdminAccount(data);

                TempData["CreateAdminAccount"] = "Admin Account Created Successfully";
                return RedirectToAction("AdminDashboard", new { id = data.Aspnetuserid });
            }
            else
            {
                TempData["CreateAdminAccountFailed"] = "Failed Create Admin Account";
                return RedirectToAction("AdminDashboard", new { id = data.Aspnetuserid });
            }
        }

        [HttpGet]
        public async Task<IActionResult> UserAccess()
        {
            Access access = await _accessRepository.UserAccess();
            return View(access);
        }

        [HttpGet]
        public async Task<IActionResult> EditUserAccess(int id)
        {
            Access access = await _accessRepository.EditUserAccess(id);
            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserAccess(Access data)
        {
            if (data.CreateAccess.Username != null)
            {
                await _accessRepository.EditUserAccess(data);

                TempData["EditUserAccess"] = "User Access Edited Successfully";
                return RedirectToAction("UserAccess");
            }
            else
            {
                TempData["EditUserAccessFailed"] = "Failed to Edit User Access";
                return RedirectToAction("UserAccess");
            }
        }
    }
}
