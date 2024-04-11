using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.Models;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels;
using DataAccessLayer.Models.CV;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.ViewModels.Patient;
using Newtonsoft.Json;

namespace HalloDoc.Controllers.Patient;

[CheckAccess("rj")]
public class DashboardController : Controller
{

    private readonly ILogger<DashboardController> _logger;
    private readonly HalloDocDbContext db;

    public DashboardController(ILogger<DashboardController> logger, HalloDocDbContext db)
    {
        _logger = logger;
        this.db = db;
    }


    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        List<Dashboard> result = await db.Requests
                        .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                        .OrderByDescending(x => x.Createddate)
                        .Select(r => new Dashboard
                        {
                            Requestid = r.Requestid,
                            Createddate = Convert.ToString(r.Createddate),
                            Status = r.Status,
                            FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid && f.Isdeleted == false),
                        })
                        .ToListAsync();


        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Document(int id)
    {
        var result = from req in db.Requests
                     join reqFile in db.Requestwisefiles
                     on req.Requestid equals reqFile.Requestid
                     where reqFile.Requestid == id
                     orderby reqFile.Createddate
                     select new Dashboard
                     {
                         Requestid = reqFile.Requestid,
                         Firstname = req.Firstname,
                         Createddate = Convert.ToString(reqFile.Createddate),
                         Filename = reqFile.Filename,
                     };
        var Req = await db.Requests.Where(x => x.Requestid == id).Select(x => x.Firstname).SingleOrDefaultAsync();

        ViewBag.id = id;
        ViewBag.Name = Req;

        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Me()
    {
        var Me = await db.Users
                    .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                    .Select(r => new PatientReq
                    {
                        Firstname = r.Firstname,
                        Lastname = r.Lastname,
                        Email = r.Email,
                        Phonenumber = r.Mobile,
                        Street = r.Street,
                        City = r.City,
                        State = r.State,
                        Zipcode = r.Zipcode,
                    })
                    .FirstOrDefaultAsync();
        return View(Me);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Me(PatientReq viewuser)
    {
        var Request = new Request();
        var Requestclient = new Requestclient();

        Request.Userid = Convert.ToInt32(CV.UserID());
        Request.Requesttypeid = 1;
        Request.Firstname = viewuser.Firstname;
        Request.Lastname = viewuser.Lastname;
        Request.Email = viewuser.Email;
        Request.Phonenumber = viewuser.Phonenumber;
        Request.Createddate = DateTime.Now;
        Request.Status = 2;

        db.Requests.Add(Request);
        await db.SaveChangesAsync();

        Requestclient.Requestid = Request.Requestid;
        Requestclient.Address = viewuser.Street + viewuser.City + viewuser.Zipcode + viewuser.State;
        Requestclient.Email = viewuser.Email;
        Requestclient.Firstname = viewuser.Firstname;
        //Requestclient.Intdate = viewuser.BirthDate.Day;
        //Requestclient.Strmonth = viewuser.BirthDate.Month.ToString();
        //Requestclient.Intyear = viewuser.BirthDate.Year;

        db.Requestclients.Add(Requestclient);
        await db.SaveChangesAsync();

        viewuser.UploadFile = UploadFiles.Upload(viewuser.Filename, Request.Requestid);

        var requestwisefile = new Requestwisefile
        {
            Requestid = Request.Requestid,
            Filename = viewuser.UploadFile,
            Createddate = DateTime.Now,
        };
        db.Requestwisefiles.Add(requestwisefile);
        await db.SaveChangesAsync();

        TempData["Me"] = "Information Submitted Successfully";
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> SomeOneElse()
    {
        var SomeOneElse = await db.Users
                            .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                            .Select(r => new PatientReq
                            {
                                Firstname = r.Firstname,
                                Lastname = r.Lastname,
                                Phonenumber = r.Mobile,
                                Email = r.Email,
                                //BirthDate = DateOnly.ParseExact(r.Intdate + "-" + r.Strmonth + "-" + r.Intyear, "dd-MM-yyyy"),
                            })
                            .FirstOrDefaultAsync();
        return View(SomeOneElse);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SomeOneElse(PatientReq viewuser)
    {
        var Request = new Request();
        var Requestclient = new Requestclient();

        Request.Requesttypeid = 2;
        Request.Userid = Convert.ToInt32(CV.UserID());
        Request.Firstname = viewuser.Firstname;
        Request.Lastname = viewuser.Lastname;
        Request.Email = viewuser.Email;
        Request.Phonenumber = viewuser.Phonenumber;
        Request.Createddate = DateTime.Now;
        Request.Status = 2;

        db.Requests.Add(Request);
        await db.SaveChangesAsync();

        Requestclient.Requestid = Request.Requestid;
        Requestclient.Address = viewuser.Street;
        Requestclient.Email = viewuser.Email;
        Requestclient.Firstname = viewuser.Firstname;
        //Requestclient.Intdate = viewuser.BirthDate.Day;
        //Requestclient.Strmonth = viewuser.BirthDate.Month.ToString();
        //Requestclient.Intyear = viewuser.BirthDate.Year;

        db.Requestclients.Add(Requestclient);
        await db.SaveChangesAsync();

        viewuser.UploadFile = UploadFiles.Upload(viewuser.Filename, Request.Requestid);

        var requestwisefile = new Requestwisefile
        {
            Requestid = Request.Requestid,
            Filename = viewuser.UploadFile,
            Createddate = DateTime.Now,
        };
        db.Requestwisefiles.Add(requestwisefile);
        await db.SaveChangesAsync();

        TempData["SomeOneElse"] = "Information Submitted Successfully";
        return RedirectToAction("Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var Profile = await db.Users
                            .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                            .Select(r => new Profile
                            {
                                Userid = r.Userid,
                                Firstname = r.Firstname,
                                Lastname = r.Lastname,
                                Phonenumber = r.Mobile,
                                Email = r.Email,
                                Street = r.Street,
                                State = r.State,
                                City = r.City,
                                Zipcode = r.Zipcode,
                            })
                            .FirstOrDefaultAsync();
        return View(Profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(Profile viewuser)
    {
        User x = await db.Users.FindAsync(viewuser.Userid);

        x.Firstname = viewuser.Firstname;
        x.Lastname = viewuser.Lastname;
        x.Email = viewuser.Email;
        x.Mobile = viewuser.Phonenumber;
        x.Street = viewuser.Street;
        x.City = viewuser.City;
        x.State = viewuser.State;
        x.Zipcode = viewuser.Zipcode;
        x.Createddate = DateTime.Now;
        x.Status = 2;
        //x.Intdate = viewuser.BirthDate.Day;
        //x.Strmonth = viewuser.BirthDate.Month.ToString();
        //x.Intyear = viewuser.BirthDate.Year;

        db.Users.Update(x);
        await db.SaveChangesAsync();

        TempData["Profile"] = "Profile Updated SUccessfully";
        return RedirectToAction("Profile");
    }


    public IActionResult Logout()
    {
        TempData["LogoutSuccess"] = "Logout Successfully";

        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile Filename, int Requestid)
    {

        if (Filename != null && Filename.Length > 0)
        {
            var fileName = Path.GetFileName(Filename.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "UploadFiles", fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                Filename.CopyTo(fileStream);
            }

            var data2 = new Requestwisefile()
            {
                Requestid = Requestid,
                Filename = Filename.FileName,
                Createddate = DateTime.Now,
            };

            db.Requestwisefiles.Add(data2);
            db.SaveChanges();
        }

        TempData["FileUpload"] = "File Upload Successfully";
        return RedirectToAction("Document", new { id = Requestid });
    }

    public IActionResult DownloadFile(string filename)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", "UploadFiles", filename);
        return PhysicalFile(path, "application/jpg", filename);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}