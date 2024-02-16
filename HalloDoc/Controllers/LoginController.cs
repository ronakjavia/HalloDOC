using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers;

public class LoginController : Controller
{
    private readonly HalloDocDbContext db;

    public LoginController( HalloDocDbContext _db)
    {
        db = _db;
    }

    public IActionResult PatientLoginPage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> PatientLoginPageAsync(Aspnetuser user)
    {
        var _uname = db.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefault();

        if (_uname != null)
        {
            TempData["success"] = "Login Successfully";
            var aspId = _uname.Id;
            HttpContext.Session.SetString("UserName", _uname.Username.ToString());
            var U = await db.Users.FirstOrDefaultAsync(m => m.Aspnetuserid == _uname.Id.ToString());
            HttpContext.Session.SetString("UserID", U.Userid.ToString());
            return RedirectToAction("Dashboard", "Dashboard");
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
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
