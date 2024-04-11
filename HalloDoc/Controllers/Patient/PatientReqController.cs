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
    private readonly IWebHostEnvironment webHost;
    private readonly HalloDocDbContext db;
    private readonly EmailConfiguration ec;

    public PatientReqController(HalloDocDbContext db, IWebHostEnvironment webHost, EmailConfiguration ec)
    {
        this.db = db;
        this.webHost = webHost;
        this.ec = ec;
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
        var Req = new Request();
        var userCount = await db.Users.CountAsync();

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

        if (viewuser.PassWord != null)
        {
            var aspNetUser = new Aspnetuser()
            {
                Id = Convert.ToString(Guid.NewGuid()),
                Username = viewuser.Email,
                Passwordhash = viewuser.PassWord,
                Email = viewuser.Email,
                Createddate = DateTime.Now,
            };

            db.Aspnetusers.Add(aspNetUser);
            await db.SaveChangesAsync();

            var user = new User()
            {
                Userid = userCount + 1,
                Aspnetuserid = aspNetUser.Id,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Createdby = aspNetUser.Id,
                Createddate = DateTime.Now,
                Intdate = viewuser.BirthDate.Day,
                Strmonth = viewuser.BirthDate.Month.ToString(),
                Intyear = viewuser.BirthDate.Year,
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

        }
        else
        {
            Req.Userid = viewuser.Userid;
        }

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
            Intdate = viewuser.BirthDate.Day,
            Strmonth = viewuser.BirthDate.Month.ToString(),
            Intyear = viewuser.BirthDate.Year,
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

        TempData["SuccessReq"] = "Successfully Created Patient Request";
        return RedirectToAction("SubmitReqScreen", "PatientReq");
    }

    public IActionResult FriendReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FriendReq(FamilyFriendReq viewuser)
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
            Intdate = viewuser.BirthDate.Day,
            Strmonth = viewuser.BirthDate.Month.ToString(),
            Intyear = viewuser.BirthDate.Year,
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

        var emailLog = new Emaillog()
        {
            Emailtemplate = "HalloDOC Request",
            Subjectname = "Your HalloDOC Request have been Created",
            Emailid = viewuser.Email,
            Confirmationnumber = viewuser.Phonenumber,
            Requestid = Req.Requestid,
            Createdate = DateTime.Now,
            Sentdate = DateTime.Now,
            Isemailsent = true,
        };
        db.Emaillogs.Add(emailLog);

        ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

        await db.SaveChangesAsync();

        TempData["SuccessReq"] = "Successfully Created Family/Friend Request";
        return RedirectToAction("SubmitReqScreen", "PatientReq");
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
                Intdate = viewuser.BirthDate.Day,
                Strmonth = Convert.ToString(viewuser.BirthDate.Month),
                Intyear = viewuser.BirthDate.Year,
            };

            db.Requestclients.Add(ReqClient);
            await db.SaveChangesAsync();

            var ReqConcierge = new Requestconcierge()
            {
                Requestid = Req.Requestid,
                Conciergeid = Con.Conciergeid,
            };

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.PhoneNumber,
                Requestid = Req.Requestid,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };
            db.Emaillogs.Add(emailLog);

            ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await db.SaveChangesAsync();

            TempData["SuccessReq"] = "Successfully Created Concierge Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed Created Concierge Request";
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
                Intdate = viewuser.BirthDate.Day,
                Strmonth = viewuser.BirthDate.Month.ToString(),
                Intyear = viewuser.BirthDate.Year,
            };

            db.Requestclients.Add(ReqClient);
            await db.SaveChangesAsync();

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.PhoneNumber,
                Requestid = Req.Requestid,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };
            db.Emaillogs.Add(emailLog);

            ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await db.SaveChangesAsync();

            TempData["SuccessReq"] = "Successfully Created Business Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed Created Business Request";
            return View();
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
