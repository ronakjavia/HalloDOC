using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.Models;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels;
using DataAccessLayer.Models.CV;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System;
using Microsoft.Extensions.Hosting;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.Build.Experimental.ProjectCache;

namespace HalloDoc.Controllers.Patient;

[CheckAccess]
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
                            Createddate = r.Createddate,
                            Status = r.Status,
                            FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid),
                        })
                        .ToListAsync();
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Document(int id)
    {
        List<Dashboard> result = await db.Requestwisefiles
                         .Where(r => r.Requestid == id)
                         .OrderByDescending(x => x.Createddate)
                         .Select(r => new Dashboard
                         {
                             Requestid = r.Requestid,
                             Createddate = DateTime.Now,
                             Filename = r.Filename,
                         })
                         .ToListAsync();

        ViewBag.id = id;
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

        return View("Dashboard", Dashboard);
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
            
        return View("Dashboard", Dashboard);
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

        db.Update(x);
        await db.SaveChangesAsync();

        return RedirectToAction("Dashboard");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();    
        
        TempData["success"] = "Logout Successfully";
        return RedirectToAction("PatientLoginPage", "Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile Filename, int Requestid)
    {

        if (Filename != null && Filename.Length > 0)
        {
            var fileName = Path.GetFileName(Filename.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", fileName);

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

            ViewBag.Message = "File uploaded successfully!";
        }
        else
        {
            ViewBag.Message = "Please select a file to upload.";
        }
        return RedirectToAction("Dashboard");

    }

    public IActionResult DownloadFile(string filename)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
        return PhysicalFile(path, "application/jpg", filename);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}