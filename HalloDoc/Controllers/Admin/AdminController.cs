using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers;
public class AdminController : Controller
{
    private readonly HalloDocDbContext db;

    public AdminController(HalloDocDbContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> AdminDashboard()
    {
        ViewBag.New = await db.Requests.Where(x => x.Status == 1).CountAsync(); 
        ViewBag.Pending = await db.Requests.Where(x => x.Status == 2).CountAsync();
        ViewBag.Active = await db.Requests.Where(x => x.Status == 3).CountAsync();
        ViewBag.Conclude = await db.Requests.Where(x => x.Status == 4).CountAsync();
        ViewBag.ToClose = await db.Requests.Where(x => x.Status == 5).CountAsync();
        ViewBag.UnPaid = await db.Requests.Where(x => x.Status == 6).CountAsync();


        var Newquery = from ReqClient in db.Requestclients
                       join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                       where Req.Status == 1
                       select new NewReq()
                       {
                           Requestid = Req.Requestid,
                           Firstname = ReqClient.Firstname + ReqClient.Lastname,
                           Requestor = Req.Firstname + Req.Lastname,
                           RequesterDate = Req.Createddate,
                           Phonenumber = ReqClient.Phonenumber,
                           Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                           Notes = ReqClient.Notes,
                           MobileRequestor = Req.Phonenumber,
                           RequestTypeId=Req.Requesttypeid,
                       };

        var Pendingquery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 2
                           select new PendingReq()
                           {
                               Requestid = Req.Requestid,
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var Activequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 3
                           select new ActiveReq()
                           {
                               Requestid = Req.Requestid,
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };
        
        var Concludequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 4
                           select new ConcludeReq()
                           {
                               Requestid = Req.Requestid,
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var ToClosequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 5
                           select new ToCloseReq()
                           {
                               Requestid = Req.Requestid,
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var UnPaidquery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 6
                           select new UnPaidReq()
                           {
                               Requestid = Req.Requestid,
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var combineReqs = new CombineReq()
        {
            New = Newquery,
            Pending = Pendingquery,
            Active = Activequery,
            Conclude = Concludequery,
            ToClose = ToClosequery,
            UnPaid = UnPaidquery,
        };

        return View(combineReqs);
    }
    public async Task<IActionResult> MyProfile()
    {
        return View();
    }
    public async Task<IActionResult> Provider()
    {
        return View();
    }
    public async Task<IActionResult> ProviderLocation()
    {
        return View();
    }
    public async Task<IActionResult> Partners()
    {
        return View();
    }
    public async Task<IActionResult> Access()
    {
        return View();
    }
    public async Task<IActionResult> Records()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ViewCase(int id)
    {
        var viewCase = db.Requestclients
                    .Where(r => r.Requestid == id)
                    .Select(r => new ViewCase
                    {
                        Notes = r.Notes,
                        Firstname = r.Firstname,
                        Lastname = r.Lastname,
                        Email = r.Email,
                        Phonenumber = r.Phonenumber,
                        Address = r.Street + r.City + " - " + r.Zipcode + ", ",
                        Region = r.State,
                    })
                    .FirstOrDefault();

        return View(viewCase);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ViewCase(int id, ViewCase viewuser)
    {
        var reqclient = db.Requestclients.Where(x => x.Requestid == id).SingleOrDefault();

        if (reqclient != null)
        {

            reqclient.Phonenumber = viewuser.Phonenumber;
            reqclient.Email = viewuser.Email;

            db.Requestclients.Update(reqclient);
            db.SaveChanges();
        }

        return View();
    }
    public async Task<IActionResult> ViewNotes()
    {
        return View();
    }

    public async Task<IActionResult> ViewUploads()
    {
        return View();
    }

    public async Task<IActionResult> Orders()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

