using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Patient;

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

    public async Task<IActionResult> CheckEmailAsync(string? email)
    {
        var emailfind = await db.Aspnetusers.Where(x => x.Email == email).SingleOrDefaultAsync();
        bool token = emailfind != null;
        
        return Json(token);
    }

    public IActionResult CreatePatientReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePatientReq(PatientReq viewuser)
    {    
        if (true)
        {
            var Req = new Request();

            if (viewuser.PassWord != null)
            {
                var aspNetUser = new Aspnetuser()
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = viewuser.Email,
                    Passwordhash = viewuser.PassWord,
                    Email = viewuser.Email,
                    Createddate = DateTime.Now,

                };

                db.Aspnetusers.Add(aspNetUser);
                await db.SaveChangesAsync();

                var user = new User()
                {
                    Aspnetuserid = aspNetUser.Id,
                    Firstname = viewuser.Firstname,
                    Lastname = viewuser.Lastname,
                    Email = viewuser.Email,
                    Createdby = aspNetUser.Id,
                    Createddate = DateTime.Now,
                    Intdate = viewuser.BirthDate.Day,
                    Intyear = viewuser.BirthDate.Year,
                    Strmonth = viewuser.BirthDate.Month.ToString(),
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();
            }
            else
            {
                Req.Userid = viewuser.Userid;
            }

            Req.Requesttypeid = 1;
            Req.Firstname = viewuser.Firstname;
            Req.Lastname = viewuser.Lastname;
            Req.Email = viewuser.Email;
            Req.Phonenumber = viewuser.Phonenumber;
            Req.Isurgentemailsent = true;
            Req.Createddate = DateTime.Now;
            Req.Status = 3;
            
            db.Requests.Add(Req);
            await db.SaveChangesAsync();

            var ReqClient = new Requestclient()
            {
                Requestid = Req.Requestid,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
            };

            db.Requestclients.Add(ReqClient);
            await db.SaveChangesAsync();


            viewuser.UploadFile = UploadFiles.Upload(viewuser.Filename, ReqClient.Requestid);

            var data2 = new Requestwisefile()
            {
                Requestid = Req.Requestid,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            db.Requestwisefiles.Add(data2);
            await db.SaveChangesAsync();

            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            return View();
        }
    }

    public IActionResult FriendReq()
    {        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FriendReq(FamilyFriendReq viewuser)
    {
        if (ModelState.IsValid)
        {
            // Family/Friend Data
            var Req = new Request()
            {
                Requesttypeid = 2,
                Status = 2,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };

            db.Requests.Add(Req);
            await db.SaveChangesAsync();

            // Patient Data
            var data2 = new Requestclient()
            {
                Requestid = Req.Requestid,
                Notes = viewuser.Notes,
                Firstname = viewuser.FF_FirstName,
                Lastname = viewuser.FF_LastName,
                Email = viewuser.FF_Email,
                Phonenumber = viewuser.FF_PhoneNumber,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
            };

            db.Requestclients.Add(data2);
            await db.SaveChangesAsync();


            viewuser.UploadFile = UploadFiles.Upload(viewuser.Filename, Req.Requestid);

            var data3 = new Requestwisefile()
            {
                Requestid = Req.Requestid,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            db.Requestwisefiles.Add(data3);
            await db.SaveChangesAsync();

            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            return View();
        }

    }

    public IActionResult ConciergeReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConciergeReq(ConciergeReq viewuser)
    {
        if (ModelState.IsValid)
        {
            // Concierge Data
            var Con = new Concierge()
            {
                Conciergename = viewuser.CON_FirstName + viewuser.CON_LastName,
                Street = viewuser.CON_Street,
                City = viewuser.CON_City,
                State = viewuser.CON_State,
                Zipcode = viewuser.CON_ZipCode,
                Createddate = DateTime.Now
            };

            db.Concierges.Add(Con);
            await db.SaveChangesAsync();

            // Concierge Data
            var Req = new Request()
            {
                Requesttypeid = 3,
                Status = 3,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };
            db.Requests.Add(Req);
            await db.SaveChangesAsync();

            // Patient Data
            var ReqClient = new Requestclient()
            {
                Requestid = Req.Requestid,
                Notes = viewuser.Symptoms,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
            };

            db.Requestclients.Add(ReqClient);
            await db.SaveChangesAsync();

            var ReqConcierge = new Requestconcierge()
            {
                Requestid = Req.Requestid,
                Conciergeid = Con.Conciergeid,
            };

            
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            return View();
        }
    }

    public IActionResult BusinessReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BusinessReq(BusinessReq viewuser)
    {
        if (!ModelState.IsValid)
        { 
            // Business Data
            var Busi = new Business()
            {
                Name = viewuser.BUP_FirstName + viewuser.BUP_LastName,
                Phonenumber = viewuser.BUP_PhoneNumber,
                Createddate = DateTime.Now,
            };

            db.Businesses.Add(Busi);
            await db.SaveChangesAsync();


            // Business Data
            var Req = new Request()
            {
                Requesttypeid = 4,
                Status = 2,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Isurgentemailsent = false,
                Createddate = DateTime.Now,
            };

            db.Requests.Add(Req);
            await db.SaveChangesAsync();

            // Patient Data
            var ReqClient = new Requestclient()
            {
                Requestid = Req.Requestid, 
                Notes = viewuser.Symptoms,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Street = viewuser.Street,
                City = viewuser.City,
                Zipcode = viewuser.ZipCode,
                State = viewuser.State,
            };

            db.Requestclients.Add(ReqClient);
            await db.SaveChangesAsync();

            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            return View();
        }
    }

    //public async Task<IActionResult> Upload(IFormFile Filename, int Requestid)
    //{
    //    if (Filename != null && Filename.Length > 0)
    //    {
    //        var file = await db.Requestwisefiles.Where(x => x.Requestid == Requestid
    //                    && x.Filename == Filename.FileName).FirstOrDefaultAsync();

    //        var fileName = Path.GetFileNameWithoutExtension(Filename.FileName);
    //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", fileName);

    //        if (file == null)
    //        {
    //            using (var fileStream = new FileStream(filePath, FileMode.Create))
    //            {
    //                Filename.CopyTo(fileStream);
    //            }

    //            var ReqFile = new Requestwisefile()
    //            {
    //                Requestid = Requestid,
    //                Filename = Filename.FileName,
    //                Createddate = DateTime.Now,
    //            };

    //            db.Requestwisefiles.Add(ReqFile);
    //            await db.SaveChangesAsync();
    //        }
    //        else if (file.Isdeleted == true)
    //        {
    //            var ReqFile = new Requestwisefile()
    //            {
    //                Createddate = DateTime.Now,
    //                Requestid = Requestid,
    //                Filename = fileName + "-Updated",
    //                Isdeleted = false,
    //            };

    //            db.Requestwisefiles.Add(ReqFile);
    //            await db.SaveChangesAsync();
    //        }
    //    return Ok();
    //    }
    //    return BadRequest("no");

    //}

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
