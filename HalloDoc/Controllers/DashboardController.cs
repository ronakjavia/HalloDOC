using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HalloDoc.ViewModels;
using DataAccessLayer.Models;
using DataAccessLayer.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using HelloDoc.Models.CV;

namespace HalloDoc.Controllers;

public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;
    private readonly HalloDocDbContext db;

    public DashboardController(ILogger<DashboardController> logger, HalloDocDbContext db)
    {
        _logger = logger;
        this.db = db;
    }

    
    public IActionResult Dashboard()
    {
        var result = db.Requests
                        .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                        .OrderByDescending(x => x.Createddate)
                        .ToList();
        return View(result);
    }

    public IActionResult Document()
    {
        return View();
    }

    public IActionResult Me()
    {
        return View();
    }

    public IActionResult SomeOneElse()
    {
        return View();
    }
    
    public IActionResult Profile()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Logout()
    {
        TempData["success"] = "Logout Successfully";
        return RedirectToAction("Index", "Home");
    }
   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UploadFile(UploadFile model)
    {
        if (ModelState.IsValid)
        {
            if (model.File != null && model.File.Length > 0)
            {
                var fileName = Path.GetFileName(model.File.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.File.CopyTo(fileStream);
                }

                ViewBag.Message = "File uploaded successfully!";
            }
            else
            {
                ViewBag.Message = "Please select a file to upload.";
            }
        }
        return RedirectToAction("Dashboard");
    }

    // public IActionResult DownloadFile(String filename) 
    // { 
    //     var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "uploads", filename);
    //     return PhysicalFile(path,"application/jpg",filename);
    // }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}