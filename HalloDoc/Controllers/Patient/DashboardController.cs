using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.Models;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels;
using DataAccessLayer.Models.CV;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.ViewModels.Patient;
using Newtonsoft.Json;
using BusinessAccessLayer.Respository.Interfaces;

namespace HalloDoc.Controllers.Patient;

[CheckAccess("rj")]
public class DashboardController : Controller
{

    private readonly IDashboardRepository _dashboardRepository;
    private readonly HalloDocDbContext _halloDocDbContext;

    public DashboardController(IDashboardRepository dashboardRepository, HalloDocDbContext halloDocDbContext)
    {
        _dashboardRepository = dashboardRepository;
        _halloDocDbContext = halloDocDbContext;
    }


    public async Task<IActionResult> Dashboard(int id)
    {
        var result = await _halloDocDbContext.Requests
                            .Where(r => r.Userid == Convert.ToInt32(id))
                            .OrderByDescending(x => x.Createddate)
                            .Select(r => new Dashboard
                            {
                                Requestid = r.Requestid,
                                Createddate = Convert.ToString(r.Createddate),
                                Status = r.Status,
                                FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid && f.Isdeleted == false),
                            })
                            .ToListAsync();

        //Dashboard dashboard = await _dashboardRepository.Dashboard(id);
        return View(result);
    }

    public async Task<IActionResult> Document(int id)
    {
        Dashboard dashboard = await _dashboardRepository.Document(id);
        var Req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).Select(x => x.Firstname).SingleOrDefaultAsync();

        ViewBag.id = id;
        ViewBag.Name = Req;

        return View(dashboard);
    }

    [HttpGet]
    public async Task<IActionResult> Me(int id)
    {
        PatientReq patientReq = await _dashboardRepository.Me(id);
        return View(patientReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Me(PatientReq viewuser)
    {
        TempData["Me"] = "Information Submitted Successfully";
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> SomeOneElse()
    {
        PatientReq patientReq = await _dashboardRepository.SomeOneElse();
        return View(patientReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SomeOneElse(PatientReq viewuser)
    {
        TempData["SomeOneElse"] = "Information Submitted Successfully";
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        Profile profile = await _dashboardRepository.Profile();
        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(Profile viewuser)
    {
        TempData["Profile"] = "Profile Updated Successfully";
        return RedirectToAction("Profile");
    }


    public IActionResult Logout()
    {
        TempData["LogoutSuccess"] = "Logout Successfully";

        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile Filename, int Requestid)
    {

        if (Filename != null && Filename.Length > 0)
        {
            TempData["FileUpload"] = "File Upload Successfully";
            return RedirectToAction("Document", new { id = Requestid });
        }
        else
        {
            TempData["FileUploadFailed"] = "File Upload Failed";
            return RedirectToAction("Document", new { id = Requestid });
        }
    }

    public IActionResult DownloadFile(string filename)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", "UploadFiles", filename);
        return PhysicalFile(path, "application/jpg", filename);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}