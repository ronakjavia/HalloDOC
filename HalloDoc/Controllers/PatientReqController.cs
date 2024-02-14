using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using HalloDoc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class PatientReqController : Controller
{
    private readonly IWebHostEnvironment _webHost;
    private readonly HalloDocDbContext db;

    public PatientReqController(HalloDocDbContext _db, IWebHostEnvironment webHost)
    {
        db = _db;
        _webHost = webHost;
    }

    public IActionResult SubmitReqScreen()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(IFormFile[] files)
    {
        foreach (var file in files)
        {
            // Get the file name from the browser
            var fileName = System.IO.Path.GetFileName(file.FileName);

            // Get file path to be uploaded
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

            // Check If file with same name exists and delete it
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            // Create a new local file and copy contents of uploaded file
            //using (var localFile = System.IO.File.OpenWrite(filePath))
            //using (var uploadedFile = file.OpenReadStream())
            //{
            //    uploadedFile.CopyTo(localFile);
            //}
        }

        ViewBag.Message = "Files are successfully uploaded";

        
        return View();
    }
    public IActionResult CreatePatientReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePatientReq(PatientReq viewuser)
    {
        if (ModelState.IsValid)
        {
            var data1 = new Requestclient()
            {
                Notes = viewuser.Notes,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Requestid = 1,
            };

            db.Requestclients.Add(data1);
            db.SaveChanges();

            var data2 = new Requestwisefile()
            {
                Requestid = 1,
                Filename = viewuser.Filename,
                Createddate = DateTime.Now,
            };


            db.Requestwisefiles.Add(data2);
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
            // Family/Friend Data
            var data1 = new Request()
            {
                Requesttypeid = 2,
                Userid = 2,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Status = 2,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };
            
            db.Requests.Add(data1);
            db.SaveChanges();

            // Patient Data
            var data2 = new Requestclient()
            {
                Notes = viewuser.Notes,
                Firstname = viewuser.Firstname2,
                Lastname = viewuser.Lastname2,
                Email = viewuser.Email2,
                Phonenumber = viewuser.Phonenumber2,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Requestid = 1,
            };
            
            db.Requestclients.Add(data2);
            db.SaveChanges();

            // Document Data
            var data3 = new Requestwisefile()
            {
                Requestid = 1,
                Filename = viewuser.Filename,
                Createddate = DateTime.Now,
            };

            db.Requestwisefiles.Add(data3);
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
    public IActionResult ConciergeReq(ConciergeReq viewuser)
    {
        if(ModelState.IsValid)
        {
            // Concierge Data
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

            // Concierge Data
            var data2 = new Request()
            {
                Requesttypeid = 2,
                Userid = 1,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Status = 4,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };

            // Patient Data
            var data3 = new Requestclient()
            {
                Notes = viewuser.Notes,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname2,
                Email = viewuser.Email2,
                Phonenumber = viewuser.Phonenumber2,
                Requestid = 1,
            };

            db.Concierges.Add(data1);
            db.Requests.Add(data2);
            db.Requestclients.Add(data3);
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
    public IActionResult BusinessReq(BusinessReq viewuser)
    {
        if (ModelState.IsValid)
        {
            // Business Data
            var data1 = new Business()
            {
                Name = viewuser.Name,
                Phonenumber = viewuser.Phonenumber,
                Createddate = DateTime.Now,
            };

            // Business Data
            var data2 = new Request()
            {
                Requesttypeid = 2,
                Userid = 1,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Status = 4,
                Casenumber = viewuser.Casenumber,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };

            // Patient Data
            var data3 = new Requestclient()
            {
                Notes = viewuser.Notes,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname2,
                Email = viewuser.Email2,
                Phonenumber = viewuser.Phonenumber2,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Requestid = 1,
            };

            db.Businesses.Add(data1);
            db.Requests.Add(data2);
            db.Requestclients.Add(data3);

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
