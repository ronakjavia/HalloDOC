using System.Diagnostics;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class LoginController : Controller
{
    private readonly ILogger<LoginController> _logger;

    public LoginController(ILogger<LoginController> logger)
    {
        _logger = logger;
    }

    
    public IActionResult PatientLoginPage()
    {
        return View("PatientLoginPage", "_LoginLayout");
    }
    public IActionResult ForgetPswd()
    {
        return View("ForgetPswd", "_LoginLayout");
    }
    
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
