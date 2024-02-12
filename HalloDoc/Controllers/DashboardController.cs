using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;

namespace HalloDoc.Controllers;

public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ILogger<DashboardController> logger)
    {
        _logger = logger;
    }

    public IActionResult Dashboard()
    {
        return View();
    }


    [HttpPost]
    [Authorize]
    public IActionResult Logout()
    {
        TempData["success"] = "Logout Successfully";
        return RedirectToAction("Index", "Home");
    }




    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}