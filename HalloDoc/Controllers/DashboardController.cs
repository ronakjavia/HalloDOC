using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using DataAccessLayer.DataContext;
using Microsoft.AspNetCore.StaticFiles;

namespace HalloDoc.Controllers;

public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;
    private readonly HalloDocDbContext db;

    public DashboardController(ILogger<DashboardController> logger, HalloDocDbContext db)
    {
        _logger = logger;
        this.db = db;
        FileNameOnServer = string.Empty;
        FileContentLength = 0;
        FileContentType = string.Empty;
    }

    public string FileNameOnServer { get; set; }
    public long FileContentLength { get; set; }
    public string FileContentType { get; set; }

    public IActionResult Dashboard()
    {
        var obj = db.Requestwisefiles.ToList();
        return View(obj);
    }


    [HttpPost]
    public IActionResult Logout()
    {
        TempData["success"] = "Logout Successfully";
        return RedirectToAction("Index", "Home");
    }
    
    public IActionResult Document()
    {
        return View();
    }

    public IActionResult Sample()
    {
      return View();
    }

    [HttpPost]
    public  IActionResult Sample(IFormFile fileToUpload)
    {
      if (fileToUpload != null && fileToUpload.Length > 0) {
        
        FileNameOnServer = Path.GetTempPath();
        FileNameOnServer += fileToUpload.FileName;
        FileContentLength = fileToUpload.Length;
        FileContentType = fileToUpload.ContentType;

        using var stream = System.IO.File.Create(FileNameOnServer);
        fileToUpload.CopyTo(stream);

        return View("Dashboard");
      }
      else {
        return View("Document");
      }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}