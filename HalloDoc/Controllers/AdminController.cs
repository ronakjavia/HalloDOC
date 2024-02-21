using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using HalloDoc.ViewModels;
using HelloDoc.Models.CV;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;
public class AdminController : Controller
{
    private readonly HalloDocDbContext db;

    public AdminController(HalloDocDbContext db)
    {
        this.db = db;
    }

    public IActionResult AdminDashboard()
    {
        var result = db.Requestclients
                        .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                        .OrderByDescending(x => x.Createddate)
                        .Select(r => new Dashboard
                        {
                            Requestid = r.Requestid,
                            Createddate = r.Createddate,
                            Status = r.Status,
                            FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid),
                        })
                        .ToList();
        return View(result);
    }
    public IActionResult MyProfile()
    {
        return View();
    }
    public IActionResult Provider()
    {
        return View();
    }
    public IActionResult ProviderLocation()
    {
        return View();
    }
    public IActionResult Partners()
    {
        return View();
    }
    public IActionResult Access()
    {
        return View();
    }
    public IActionResult Records()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

