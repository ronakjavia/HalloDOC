using System.Data.Common;
using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class LoginController : Controller
{
    private readonly ApplicationDbContext db;

    public LoginController( ApplicationDbContext _db)
    {
        db = _db;
    }

    public IActionResult PatientLoginPage()
    {
        return View();
    }

    [HttpPost]
    public IActionResult PatientLoginPage(Aspnetuser user)
    {
        var _uname = db.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefault();

        if (_uname != null)
        {
            TempData["success"] = "Login Successfully";
            return RedirectToAction("Dashboard");
        }

        else
        {
            TempData["error"] = "Login Failed";
            return View();
        }
        
    }


    public IActionResult Dashboard()
    {
        return View();
    }
    public IActionResult ForgetPswd()
    {
        return View();
    }
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
