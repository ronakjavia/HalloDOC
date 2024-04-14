using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers;

[CheckAccess("admin-rj")]
public class AdminController : Controller
{
    private readonly IAdminRepository _adminRepository;
    private readonly HalloDocDbContext _halloDocDbContext;

    public AdminController(IAdminRepository adminRepository, HalloDocDbContext halloDocDbContext)
    {
        _adminRepository = adminRepository;
        _halloDocDbContext = halloDocDbContext;
    }

    public async Task<IActionResult> AdminDashboard()
    {
        ViewBag.New = await _halloDocDbContext.Requests.Where(x => x.Status == 1 && x.Isdeleted != true).CountAsync();
        ViewBag.Pending = await _halloDocDbContext.Requests.Where(x => x.Status == 2 && x.Isdeleted != true).CountAsync();
        ViewBag.Active = await _halloDocDbContext.Requests.Where(x => x.Status == 3 && x.Isdeleted != true).CountAsync();
        ViewBag.Conclude = await _halloDocDbContext.Requests.Where(x => x.Status == 4 && x.Isdeleted != true).CountAsync();
        ViewBag.ToClose = await _halloDocDbContext.Requests.Where(x => x.Status == 5 && x.Isdeleted != true).CountAsync();
        ViewBag.UnPaid = await _halloDocDbContext.Requests.Where(x => x.Status == 6 && x.Isdeleted != true).CountAsync();

        ViewBag.CurrentPage = 1;
        ViewBag.TotalPages = 10;

        CombineReq combineReq = await _adminRepository.AdminDashboard();

        return View(combineReq);
    }

    [HttpGet]
    public async Task<IActionResult> MyProfile(int id)
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> MyProfile(Main mpf)
    {
        if (await _adminRepository.MyProfile(mpf))
        {
            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else
        {
            return View();
        }
    }

    public async Task<IActionResult> CreateReq()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateReq(CreateReq data)
    {
        if (await _adminRepository.CreateReq(data))
        {
            TempData["CreateReq"] = "Request Created Successfully";
            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> SendLink(CombineReq cr)
    {
        if (await _adminRepository.SendLink(cr))
        {
            TempData["SendLink"] = "Mail Send to Patient for Submitting Request";
            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return View();
        }
    }

    public IActionResult Logout()
    {
        TempData["LogoutSuccess"] = "Logout Successfully";

        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    public async Task<IActionResult> _Newww(int page = 1, int pageSize = 3)
    {
        CombineReq combineReq = await _adminRepository._Newww(page, pageSize);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = combineReq.totalPages;

        return PartialView("/Views/Admin/_Newww.cshtml", combineReq);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

