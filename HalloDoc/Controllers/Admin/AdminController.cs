using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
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
        // var new = db.Requests.Count();
        return View();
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

    public IActionResult ViewCase()
    {
        return View();
    }
    public IActionResult ViewNotes()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

