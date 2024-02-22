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

namespace HalloDoc.Controllers;

public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;
    private readonly HalloDocDbContext db;

    public DashboardController(ILogger<DashboardController> logger, HalloDocDbContext db)
    {
        _logger = logger;
        this.db = db;
    }


    public IActionResult Dashboard()
    {
        var result = db.Requests
                        .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                        .OrderByDescending(x => x.Createddate)
                        .Select(r => new Dashboard
                        {
                            Requestid = r.Requestid,
                            Createddate = r.Createddate,
                            Status = r.Status,
                            FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid),
                        })
                        .ToList();
        return View(result);
    }

    public IActionResult Document(int id)
    {
       List<Dashboard> result = db.Requestwisefiles
                        .Where(r => r.Requestid == id)
                        .OrderByDescending(x => x.Createddate)
                        .Select(r => new Dashboard
                        {
                            Requestid = r.Requestid,
                            Createddate = DateTime.Now,
                            Filename = r.Filename,
                        })
                        .ToList();

        ViewBag.id=id;
        return View(result);
    }

    public IActionResult Me()
    {
        var Me = db.Users
                    .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                    .Select(r => new PatientReq
                    {
                        Firstname = r.Firstname,
                        Lastname = r.Lastname,
                        Email = r.Email,
                        Phonenumber = r.Mobile,
                    })
                    .FirstOrDefault();
        return View(Me);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Me(PatientReq viewuser)
    {
        if (ModelState.IsValid)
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

            viewuser.Filename = UploadFiles.Upload(viewuser.UploadFile, Request.Requestid);

            var requestwisefile = new Requestwisefile
            {
                Requestid = Request.Requestid,
                Filename = viewuser.Filename,
                Createddate = DateTime.Now,
            };
            db.Requestwisefiles.Add(requestwisefile);
            await db.SaveChangesAsync();

        }
        else
        {
            return View("Dashboard", Dashboard);
        }

        return View("Me", "Dashboard");
    }

    public IActionResult SomeOneElse()
    {
        var SomeOneElse = db.Users
                            .Where(r => r.Userid == Convert.ToInt32(CV.UserID()))
                            .Select(r => new PatientReq
                            {
                                Firstname = r.Firstname,
                                Lastname = r.Lastname,
                                Phonenumber = r.Mobile,
                                Email = r.Email,
                            })
                            .FirstOrDefault();
        return View(SomeOneElse);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SomeOneElse(PatientReq viewuser)
    {
        if (ModelState.IsValid)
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

            viewuser.Filename = UploadFiles.Upload(viewuser.UploadFile, Request.Requestid);

            var requestwisefile = new Requestwisefile
            {
                Requestid = Request.Requestid,
                Filename = viewuser.Filename,
                Createddate = DateTime.Now,
            };
            db.Requestwisefiles.Add(requestwisefile);
            await db.SaveChangesAsync();

        }
        else
        {
            return View("Dashboard", Dashboard);
        }

        return View("SomeOneElse", "Dashboard");
    }

    public IActionResult Profile()
    {
        var Profile = db.Users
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
                            .FirstOrDefault();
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

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["success"] = "Logout Successfully";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile File, int Requestid)
    {
        
            if (File != null && File.Length > 0)
            {
                var fileName = Path.GetFileName(File.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    File.CopyTo(fileStream);
                }

                var data2 = new Requestwisefile()
                {
                    Requestid = Requestid,
                    Filename = File.FileName,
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

    public IActionResult DownloadFile(String filename)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
        return PhysicalFile(path, "application/jpg", filename);
    }

    public async Task<IActionResult> DownloadAllFiles(int requestId)
    {
        try
        {
            // Fetch all document details for the given request:
            var documentDetails = db.Requestwisefiles.Where(m => m.Requestid == requestId).ToList();

            if (documentDetails == null || documentDetails.Count == 0)
            {
                return NotFound("No documents found for download");
            }

            // Create a unique zip file name
            var zipFileName = $"Documents_{DateTime.Now:yyyyMMddHHmmss}.zip";
            var zipFilePath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "DownloadableZipss", zipFileName);

            // Create the directory if it doesn't exist
            var zipDirectory = Path.GetDirectoryName(zipFilePath);
            if (!Directory.Exists(zipDirectory))
            {
                Directory.CreateDirectory(zipDirectory);
            }

            // Create a new zip archive
            using (var zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
            {
                // Add each document to the zip archive
                foreach (var document in documentDetails)
                {
                    var documentPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", document.Filename);
                    zipArchive.CreateEntryFromFile(documentPath, document.Filename);
                }
            }

            // Return the zip file for download
            var zipFileBytes = await System.IO.File.ReadAllBytesAsync(zipFilePath);
            return File(zipFileBytes, "application/zip", zipFileName);
        }
        catch
        {
            return BadRequest("Error downloading files");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}