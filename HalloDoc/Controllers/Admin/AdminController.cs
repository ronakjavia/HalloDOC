using System.Data;
using System.Diagnostics;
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

    [HttpGet]
    public async Task<IActionResult> AdminDashboard(int Id)
    {
        ViewBag.New = await (from ReqClient in _halloDocDbContext.Requestclients
                             join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                             join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                             where Req.Status == 1 && Req.Isdeleted != true
                             select Req).CountAsync();

        ViewBag.Pending = await (from ReqClient in _halloDocDbContext.Requestclients
                                 join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                 join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                 where Req.Status == 2 && Req.Isdeleted != true
                                 select Req).CountAsync();

        ViewBag.Active = await (from ReqClient in _halloDocDbContext.Requestclients
                                join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                where Req.Status == 3 && Req.Isdeleted != true
                                select Req).CountAsync();

        ViewBag.Conclude = await (from ReqClient in _halloDocDbContext.Requestclients
                                  join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                  join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                  where Req.Status == 4 && Req.Isdeleted != true
                                  select Req).CountAsync();

        ViewBag.ToClose = await (from ReqClient in _halloDocDbContext.Requestclients
                                 join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                 join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                 where Req.Status == 5 && Req.Isdeleted != true
                                 select Req).CountAsync();

        ViewBag.UnPaid = await (from ReqClient in _halloDocDbContext.Requestclients
                                join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                where Req.Status == 6 && Req.Isdeleted != true
                                select Req).CountAsync();

        CombineReq combineReq = await _adminRepository.AdminDashboard(Id);

        return View(combineReq);
    }

    [HttpGet]
    public async Task<IActionResult> MyProfile(int id)
    {
        Main main = await _adminRepository.MyProfile(id);
        return View(main);
    }

    [HttpPost]
    public async Task<IActionResult> MyProfile(Main mpf)
    {
        if (mpf.Profile.Adminid != null)
        {
            await _adminRepository.MyProfile(mpf);

            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else
        {
            TempData["MyProfileFailed"] = "Failed to Update MyProfile";
            return View();
        }
    }

    [HttpGet]
    public async Task<IActionResult> CreateReq()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateReq(CreateReq data)
    {
        if (data.Firstname != null)
        {
            await _adminRepository.CreateReq(data);

            TempData["CreateReq"] = "Request Created Successfully";
            return RedirectToAction("AdminDashboard", new { id = data.Userid });
        }
        else
        {
            TempData["CreateReqFailed"] = "Failed to Create Request";
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> SendLink(CombineReq cr)
    {
        if (cr.SendLink.Firstname != null)
        {
            await _adminRepository.SendLink(cr);

            TempData["SendLink"] = "Mail Send to Patient for Submitting Request";
            return RedirectToAction("AdminDashboard", new { id = cr.SendLink.Userid });
        }
        else
        {
            TempData["SendLinkFailed"] = "Failed to Send Mail";
            return View();
        }
    }

    public IActionResult Logout()
    {
        TempData["LogoutSuccess"] = "Logout Successfully";

        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

