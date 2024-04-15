using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers;

[CheckAccess2]
public class LoginController : Controller
{
    private readonly HalloDocDbContext db;
    private readonly EmailConfiguration _emailConfiguration;

    public LoginController(HalloDocDbContext _db, EmailConfiguration emailConfiguration)
    {
        db = _db;
        _emailConfiguration = emailConfiguration;
    }

    public IActionResult LoginPage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> LoginPage(Aspnetuser user, int Id)
    {
        var _uname = await db.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefaultAsync();

        if (_uname != null)
        {
            var username = _uname.Username.ToString();
            HttpContext.Session.SetString("UserName", username);
            var U = await db.Users.FirstOrDefaultAsync(m => m.Aspnetuserid == _uname.Id.ToString());
            HttpContext.Session.SetString("UserID", U.Userid.ToString());
            HttpContext.Session.SetString("role", username);

            if (username == "admin-rj")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("AdminDashboard", "Admin", new { Id = _uname.Id });
            }
            else if (username == "rj")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("Dashboard", "Dashboard", new { Id = _uname.Id });
            }
            else if (username == "Physician1")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("ProviderDash", "Provider", new { Id = _uname.Id });
            }
        }

        TempData["LoginError"] = "Login Failed";
        return View();
    }

    public IActionResult ForgetPswd()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPswd(Aspnetuser viewuser)
    {
        var user = await db.Aspnetusers.Where(x => x.Email == viewuser.Email).SingleOrDefaultAsync();

        if (user == null)
        {
            TempData["ResetFailed"] = "Please Enter Valid Email";
            return RedirectToAction("ForgetPswd");
        }
        else
        {
            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "sub", "body");

            TempData["ForgetEmailSend"] = "Email Send Successfully";
            return RedirectToAction("Index", "Home");
        }

    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
