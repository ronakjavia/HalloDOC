using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using HalloDoc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class PatientReqController : Controller
{
    private readonly HalloDocDbContext db;

    public PatientReqController(HalloDocDbContext _db)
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePatientReq(Requestclient user)
    {
        if (!ModelState.IsValid)
        {
            var data1 = new Requestclient()
            {
                Firstname = user.Firstname,
                Requestid = user.Requestid,
            };

            db.Requestclients.Add(data1);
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
    
    public IActionResult FriendReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FriendReq(FamilyFriendReq viewuser)
    {
        if (!ModelState.IsValid)
        {
            var data1 = new Request()
            {
                Requesttypeid = 11,
                Status = 101,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };

            var data2 = new Requestclient()
            {
                Firstname = viewuser.Firstname,
                Requestid = viewuser.Requestid,
            };

            db.Requests.Add(data1);
            db.Requestclients.Add(data2);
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
    public IActionResult ConciergeReq(CreateConciergeReq viewuser)
    {
        if(!ModelState.IsValid)
        {
            var data1 = new Concierge()
            {
                Conciergename = viewuser.Conciergename,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Createddate = DateTime.Now,
                Regionid = viewuser.Regionid,
            };
            
            var data2 = new Requestclient()
            {
                Firstname = viewuser.Conciergename,
                Requestid = viewuser.Requestid,
            };
            
            db.Concierges.Add(data1);
            db.Requestclients.Add(data2);
            db.SaveChanges();

            TempData["success"] = "Data Added Successfully";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["error"] = "Data Adding Failed";
            return RedirectToAction("BusinessReq", "PatientReq");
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
        if (!ModelState.IsValid)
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
