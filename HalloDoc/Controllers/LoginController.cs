using System.Diagnostics;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

[CheckAccess2]
public class LoginController : Controller
{
    private readonly ILoginRepository _loginRepository;
    private readonly EmailConfiguration _emailConfiguration;

    public LoginController(ILoginRepository loginRepository, EmailConfiguration emailConfiguration)
    {
        _loginRepository = loginRepository;
        _emailConfiguration = emailConfiguration;
    }

    public IActionResult LoginPage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> LoginPage(Aspnetuser user, int Id)
    {
        string str = await _loginRepository.LoginPage(user, Id);

        if (str != null)
        {
            var Username = str.Split(",")[0];
            var AspId = str.Split(",")[1];
            var UserId = str.Split(",")[2];

            HttpContext.Session.SetString("UserName", Username);
            HttpContext.Session.SetString("UserID", UserId);
            HttpContext.Session.SetString("role", Username);

            if (Username == "admin-rj")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("AdminDashboard", "Admin", new { Id = UserId});
            }
            else if (Username == "rj")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("Dashboard", "Dashboard", new { Id = UserId });
            }
            else if (Username == "Physician1")
            {
                TempData["LoginSuccess"] = "Login Successfully";
                return RedirectToAction("ProviderDash", "Provider", new { Id = UserId });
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
        Aspnetuser aspnetuser = await _loginRepository.ForgetPswd(viewuser);

        if (aspnetuser == null)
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
