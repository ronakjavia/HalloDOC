using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.Models;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Patient;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.ViewModels;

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


    public IActionResult Dashboard(int Id)
    {
        var dashboard = _dashboardRepository.Dashboard(Id);

        return View(dashboard);
    }

    public IActionResult Document(int id)
    {
        ViewBag.id = id;
        ViewBag.Name = _halloDocDbContext.Requests.Where(x => x.Requestid == id).Select(x => x.Firstname).SingleOrDefault();

        var document = _dashboardRepository.Document(id);
        return View(document);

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
        await _dashboardRepository.Me(viewuser);

        TempData["Me"] = "Information Submitted Successfully";
        return RedirectToAction("Me", viewuser);
    }

    [HttpGet]
    public async Task<IActionResult> SomeOneElse(int Id)
    {
        PatientReq patientReq = await _dashboardRepository.SomeOneElse(Id);
        return View(patientReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SomeOneElse(PatientReq viewuser)
    {
        await _dashboardRepository.SomeOneElse(viewuser);

        TempData["SomeOneElse"] = "Information Submitted Successfully";
        return RedirectToAction("SomeOneElse", viewuser);
    }

    [HttpGet]
    public async Task<IActionResult> Profile(int Id)
    {
        Profile profile = await _dashboardRepository.Profile(Id);
        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(Profile viewuser)
    {
        await _dashboardRepository.Profile(viewuser);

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
            _dashboardRepository.Upload(Filename, Requestid);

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