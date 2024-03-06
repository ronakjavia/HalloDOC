using System.Diagnostics;
using System.Text.Encodings.Web;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers;

[CheckAccess2]
public class LoginController : Controller
{
    private readonly HalloDocDbContext db;
    private readonly EmailConfiguration _emailConfiguration;

    public LoginController(HalloDocDbContext _db,EmailConfiguration emailConfiguration)
    {
        db = _db;
        _emailConfiguration = emailConfiguration;
    }

    public IActionResult PatientLoginPage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> PatientLoginPage(Aspnetuser user)
    {
        var _uname = await db.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefaultAsync();

        if (_uname != null)
        {
            var username = _uname.Username.ToString();
            HttpContext.Session.SetString("UserName", username);
            var U = await db.Users.FirstOrDefaultAsync(m => m.Aspnetuserid == _uname.Id.ToString());
            HttpContext.Session.SetString("UserID", U.Userid.ToString());
            HttpContext.Session.SetString("role","admin");

            if (username == "admin-rj")
            {
                TempData["success"] = "Login Successfully";
                return RedirectToAction("AdminDashboard", "Admin");
            }
            else
            {
                TempData["success"] = "Login Successfully";
                return RedirectToAction("Dashboard", "Dashboard");
            }
        }

        else
        {
            TempData["error"] = "Login Failed";
            return View();
        }

    }

    public IActionResult ForgetPswd()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPswd(Aspnetuser viewuser)
    {
        var user = await db.Aspnetusers.Where(x => x.Email == viewuser.Email).FirstOrDefaultAsync();

        if (user != null)
        {
            return RedirectToAction("PatientLoginPage");
        }
        else
        {
            _emailConfiguration.SendMail("wekofa6479@bizatop.com", "hjbhj", "jhbhj");
            return RedirectToAction("Index", "Home");
        }

    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
