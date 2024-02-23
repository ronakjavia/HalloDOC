using System.Diagnostics;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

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
        ViewBag.New = db.Requests.Where(x => x.Status == 1).Count();
        ViewBag.Pending = db.Requests.Where(x => x.Status == 2).Count();
        ViewBag.Active = db.Requests.Where(x => x.Status == 3).Count();
        ViewBag.Conclude = db.Requests.Where(x => x.Status == 4).Count();
        ViewBag.ToClose = db.Requests.Where(x => x.Status == 5).Count();
        ViewBag.UnPaid = db.Requests.Where(x => x.Status == 6).Count();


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

        var combineReqs = new CombineReq()
        {
            New = Newquery,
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

