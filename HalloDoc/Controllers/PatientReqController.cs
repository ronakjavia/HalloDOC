using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class PatientReqController : Controller
{
    private readonly ApplicationDbContext db;

    public PatientReqController(ApplicationDbContext _db)
    {
        db = _db;
    }

    public IActionResult SubmitReqScreen()
    {
        return View();
    }

    public IActionResult CreatePatientReq()
    {
        return View();
    }
    
    public IActionResult FriendReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FriendReq(User user)
    {
        if (ModelState.IsValid)
        {
            db.Users.Add(user);
            db.SaveChanges();

            TempData["success"] = "Data Added Successfully";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["error"] = "Data Adding Failed";
            return View();
        }

    }
    public IActionResult ConciergeReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ConciergeReq(Concierge user)
    {
        if(ModelState.IsValid)
        {
            db.Concierges.Add(user);
            db.SaveChanges();

            TempData["success"] = "Data Added Successfully";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["error"] = "Data Adding Failed";
            return View();
        }
    }
    public IActionResult BusinessReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BusinessReq(Business user)
    {
        if (ModelState.IsValid)
        {
            db.Businesses.Add(user);
            db.SaveChanges();

            TempData["success"] = "Data Added Successfully";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["error"] = "Data Adding Failed";
            return View();
        }
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
