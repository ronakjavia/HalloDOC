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
                           Firstname = ReqClient.Firstname + ReqClient.Lastname,
                           Requestor = Req.Firstname + Req.Lastname,
                           RequesterDate = Req.Createddate,
                           Phonenumber = ReqClient.Phonenumber,
                           Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
                           Notes = ReqClient.Notes,
                           MobileRequestor = Req.Phonenumber,
                           RequestTypeId=Req.Requesttypeid,
                       };

        var Pendingquery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 2
                           select new PendingReq()
                           {
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var Activequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 3
                           select new ActiveReq()
                           {
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };
        
        var Concludequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 4
                           select new ConcludeReq()
                           {
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };

        var ToClosequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 5
                           select new ToCloseReq()
                           {
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId=Req.Requesttypeid,
                           };
        var UnPaidquery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 6
                           select new UnPaidReq()
                           {
                               Firstname = ReqClient.Firstname + ReqClient.Lastname,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + ReqClient.City + ReqClient.Street + ReqClient.Zipcode,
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
    public IActionResult MyProfile()
    {
        return View();
    }
    public IActionResult Provider()
    {
        return View();
    }
    public IActionResult ProviderLocation()
    {
        return View();
    }
    public IActionResult Partners()
    {
        return View();
    }
    public IActionResult Access()
    {
        return View();
    }
    public IActionResult Records()
    {
        return View();
    }
    public IActionResult ViewCase()
    {
        return View();
    }
    public IActionResult ViewNotes()
    {
        return View();
    }

    public async Task<IActionResult> ViewUploads()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

