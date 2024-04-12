using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PagedList;


namespace HalloDoc.Controllers;

[CheckAccess("admin-rj")]
public class AdminController : Controller
{
    private readonly HalloDocDbContext db;

    private readonly EmailConfiguration ec;

    public AdminController(HalloDocDbContext db, EmailConfiguration ec)
    {
        this.db = db;
        this.ec = ec;
    }

    public async Task<IActionResult> AdminDashboard(int page = 1, int pageSize = 3)
    {
        ViewBag.New = await db.Requests.Where(x => x.Status == 1 && x.Isdeleted != true).CountAsync();
        ViewBag.Pending = await db.Requests.Where(x => x.Status == 2 && x.Isdeleted != true).CountAsync();
        ViewBag.Active = await db.Requests.Where(x => x.Status == 3 && x.Isdeleted != true).CountAsync();
        ViewBag.Conclude = await db.Requests.Where(x => x.Status == 4 && x.Isdeleted != true).CountAsync();
        ViewBag.ToClose = await db.Requests.Where(x => x.Status == 5 && x.Isdeleted != true).CountAsync();
        ViewBag.UnPaid = await db.Requests.Where(x => x.Status == 6 && x.Isdeleted != true).CountAsync();

        var Newquery = from ReqClient in db.Requestclients
                       join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                       where Req.Status == 1 && Req.Isdeleted != true
                       select new NewReq()
                       {
                           Requestclientid = ReqClient.Requestclientid,
                           Requestid = Req.Requestid,
                           Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                           Firstname = ReqClient.Firstname,
                           Lastname = ReqClient.Lastname,
                           DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                           Email = ReqClient.Email,
                           Requestor = Req.Firstname + Req.Lastname,
                           RequesterDate = Req.Createddate,
                           Phonenumber = ReqClient.Phonenumber,
                           Status = Req.Status,
                           Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                           Notes = ReqClient.Notes,
                           MobileRequestor = Req.Phonenumber,
                           RequestTypeId = Req.Requesttypeid,
                       };

        var Pendingquery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
                           where Req.Status == 2 && Req.Isdeleted != true
                           select new PendingReq()
                           {
                               Requestid = Req.Requestid,
                               Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                               Firstname = ReqClient.Firstname,
                               Lastname = ReqClient.Lastname,
                               DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                               Email = ReqClient.Email,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId = Req.Requesttypeid,
                               PhysicianId = phy.Physicianid,
                               PhysicianName = phy.Firstname,
                           };

        var Activequery = from ReqClient in db.Requestclients
                          join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                          join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
                          where Req.Status == 3 && Req.Isdeleted != true
                          select new ActiveReq()
                          {
                              Requestid = Req.Requestid,
                              Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                              Firstname = ReqClient.Firstname,
                              Lastname = ReqClient.Lastname,
                              DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                              Email = ReqClient.Email,
                              Requestor = Req.Firstname + Req.Lastname,
                              RequesterDate = Req.Createddate,
                              Phonenumber = ReqClient.Phonenumber,
                              Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                              Notes = ReqClient.Notes,
                              MobileRequestor = Req.Phonenumber,
                              RequestTypeId = Req.Requesttypeid,
                              PhysicianId = phy.Physicianid,
                              PhysicianName = phy.Firstname,
                          };

        var Concludequery = from ReqClient in db.Requestclients
                            join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                            join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
                            where Req.Status == 4 && Req.Isdeleted != true
                            select new ConcludeReq()
                            {
                                Requestid = Req.Requestid,
                                Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                                Firstname = ReqClient.Firstname,
                                Lastname = ReqClient.Lastname,
                                DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                                Email = ReqClient.Email,
                                Requestor = Req.Firstname + Req.Lastname,
                                RequesterDate = Req.Createddate,
                                Phonenumber = ReqClient.Phonenumber,
                                Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                                MobileRequestor = Req.Phonenumber,
                                RequestTypeId = Req.Requesttypeid,
                                PhysicianId = phy.Physicianid,
                                PhysicianName = phy.Firstname,
                            };

        var ToClosequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
                           where Req.Status == 5 && Req.Isdeleted != true
                           select new ToCloseReq()
                           {
                               Requestid = Req.Requestid,
                               Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                               Firstname = ReqClient.Firstname,
                               Lastname = ReqClient.Lastname,
                               DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                               Email = ReqClient.Email,
                               Requestor = Req.Firstname + Req.Lastname,
                               RequesterDate = Req.Createddate,
                               Phonenumber = ReqClient.Phonenumber,
                               Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                               Notes = ReqClient.Notes,
                               State = ReqClient.State,
                               MobileRequestor = Req.Phonenumber,
                               RequestTypeId = Req.Requesttypeid,
                               PhysicianId = phy.Physicianid,
                               PhysicianName = phy.Firstname,
                           };

        var UnPaidquery = from ReqClient in db.Requestclients
                          join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                          join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
                          where Req.Status == 6 && Req.Isdeleted != true
                          select new UnPaidReq()
                          {
                              Requestid = Req.Requestid,
                              Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                              Firstname = ReqClient.Firstname,
                              Lastname = ReqClient.Lastname,
                              DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                              Email = ReqClient.Email,
                              Requestor = Req.Firstname + Req.Lastname,
                              RequesterDate = Req.Createddate,
                              Phonenumber = ReqClient.Phonenumber,
                              Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                              Notes = ReqClient.Notes,
                              MobileRequestor = Req.Phonenumber,
                              RequestTypeId = Req.Requesttypeid,
                              PhysicianId = phy.Physicianid,
                              PhysicianName = phy.Firstname,
                          };

        var combineReqs = new CombineReq();

        // Pagination for NewReq
        var model1 = Newquery;
        var totalCount1 = model1.Count();
        var totalPages1 = (int)Math.Ceiling((double)totalCount1 / pageSize);
        var items1 = model1.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages1;

        // Pagination for PendingReq
        var model2 = Pendingquery;
        var totalCount2 = model2.Count();
        var totalPages2 = (int)Math.Ceiling((double)totalCount2 / pageSize);
        var items2 = model2.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages2;

        // Pagination for ActiveReq
        var model3 = Activequery;
        var totalCount3 = model3.Count();
        var totalPages3 = (int)Math.Ceiling((double)totalCount3 / pageSize);
        var items3 = model3.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages3;

        // Pagination for PendingReq
        var model4 = Concludequery;
        var totalCount4 = model4.Count();
        var totalPages4 = (int)Math.Ceiling((double)totalCount4 / pageSize);
        var items4 = model4.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages4;

        // Pagination for ToCloseReq
        var model5 = ToClosequery;
        var totalCount5 = model5.Count();
        var totalPages5 = (int)Math.Ceiling((double)totalCount5 / pageSize);
        var items5 = model5.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages5;

        // Pagination for UnpaidReq
        var model6 = UnPaidquery;
        var totalCount6 = model6.Count();
        var totalPages6 = (int)Math.Ceiling((double)totalCount6 / pageSize);
        var items6 = model6.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages6;


        combineReqs.CaseTags = await db.Casetags.ToListAsync();
        combineReqs.Physicians = await db.Physicians.ToListAsync();
        combineReqs.Regions = await db.Regions.ToListAsync();
        combineReqs.New = items1;
        combineReqs.Pending = items2;
        combineReqs.Active = items3;
        combineReqs.Conclude = items4;
        combineReqs.ToClose = items5;
        combineReqs.UnPaid = items6;
        
        //combineReqs.New = Newquery;
        //combineReqs.Pending = Pendingquery;
        //combineReqs.Active = Activequery;
        //combineReqs.Conclude = Concludequery;
        //combineReqs.ToClose = ToClosequery;
        //combineReqs.UnPaid = UnPaidquery;


        return View(combineReqs);
    }

    [HttpGet]
    public async Task<IActionResult> MyProfile(int id)
    {
        var main = new Main();
        var profile = new MyProfile();

        main.Regions = await db.Regions.ToListAsync();
        main.Roles = await db.Roles.ToListAsync();

        if (id != null)
        {
            var admin = await db.Admins.Where(x => x.Aspnetuserid == Convert.ToString(id)).FirstOrDefaultAsync();
            var aspnetuser = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(id)).FirstOrDefaultAsync();
            var region = await db.Regions.Where(x => x.Regionid == admin.Regionid).FirstOrDefaultAsync();
            List<int?> AdminList = await db.Adminregions.Where(x => x.Adminid == admin.Adminid).Select(x => x.Regionid).ToListAsync();

            profile.Adminid = admin.Adminid;
            profile.Aspnetuserid = Convert.ToString(id);
            profile.UserName = aspnetuser.Username;
            profile.Firstname = admin.Firstname;
            profile.Lastname = admin.Lastname;
            profile.Email = admin.Email;
            profile.Mobile = admin.Mobile;
            profile.Address1 = admin.Address1;
            profile.Address2 = admin.Address2;
            profile.City = admin.City;
            profile.Zipcode = admin.Zip;
            profile.Regionid = admin.Regionid;
            profile.AltMobile = admin.Altphone;
            profile.Roleid = admin.Roleid;
            profile.Status = admin.Status;
            profile.Modifiedby = aspnetuser.Username;
            profile.Modifieddate = DateTime.Now;
            main.List = AdminList;
            main.Profile = profile;

            return View(main);
        }
        else
        {
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> MyProfile(Main mpf)
    {
        if (mpf.Profile.profilecount == 1)
        {
            var admin = await db.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();
            var aspnetuser = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

            aspnetuser.Username = mpf.Profile.UserName;

            db.Aspnetusers.Update(aspnetuser);
            await db.SaveChangesAsync();

            admin.Aspnetuserid = mpf.Profile.Aspnetuserid;
            admin.Roleid = mpf.Profile.Roleid;
            admin.Status = mpf.Profile.Status;

            db.Admins.Update(admin);
            await db.SaveChangesAsync();

            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else if (mpf.Profile.profilecount == 2)
        {
            var admin = await db.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

            admin.Firstname = mpf.Profile.Firstname;
            admin.Lastname = mpf.Profile.Lastname;
            admin.Email = mpf.Profile.Email;
            admin.Mobile = mpf.Profile.Mobile;

            db.Admins.Update(admin);
            await db.SaveChangesAsync();

            List<int> List = mpf.Profile.CheckBoxList.Split(", ").Select(int.Parse).ToList();

            db.Adminregions.RemoveRange(db.Adminregions.Where(z => z.Adminid == mpf.Profile.Adminid));
            await db.SaveChangesAsync();

            foreach (int x in List)
            {
                var ar = new Adminregion()
                {
                    Regionid = x,
                    Adminid = admin.Adminid,
                };

                db.Adminregions.Add(ar);
                await db.SaveChangesAsync();
            }

            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else if (mpf.Profile.profilecount == 3)
        {
            var admin = await db.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

            admin.Address1 = mpf.Profile.Address1;
            admin.Address2 = mpf.Profile.Address2;
            admin.City = mpf.Profile.City;
            admin.Zip = mpf.Profile.Zipcode;
            admin.Altphone = mpf.Profile.AltMobile;

            db.Admins.Update(admin);
            await db.SaveChangesAsync();

            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else if (mpf.Profile.profilecount == 4)
        {
            var aspnetuser = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

            aspnetuser.Passwordhash = mpf.Profile.Password;

            db.Aspnetusers.Update(aspnetuser);
            await db.SaveChangesAsync();

            TempData["MyProfile"] = "MyProfile Updated Successfully";
            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }

        return View();
    }

    public async Task<IActionResult> CreateReq()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateReq(CreateReq data)
    {
        var Req = new Request();

        Req.Requesttypeid = 1;
        Req.Status = 1;
        Req.Firstname = data.Firstname;
        Req.Lastname = data.Lastname;
        Req.Email = data.Email;
        Req.Phonenumber = data.Phonenumber;
        Req.Isurgentemailsent = true;
        Req.Createddate = DateTime.Now;

        db.Requests.Add(Req);
        await db.SaveChangesAsync();

        var ReqClient = new Requestclient();

        ReqClient.Requestid = Req.Requestid;
        ReqClient.Firstname = "Admin-rj";
        ReqClient.Street = data.Street;
        ReqClient.City = data.City;
        ReqClient.State = data.State;
        ReqClient.Zipcode = data.Zipcode;

        db.Requestclients.Add(ReqClient);
        await db.SaveChangesAsync();

        TempData["CreateReq"] = "Request Created Successfully";
        return RedirectToAction("AdminDashboard");
    }

    [HttpPost]
    public async Task<IActionResult> SendLink(CombineReq cr)
    {
        var req = await db.Requests.Where(x => x.Firstname == cr.SendLink.Firstname).FirstOrDefaultAsync();

        var emailLog = new Emaillog()
        {
            Emailtemplate = "Mail for Submitting Request",
            Subjectname = "Hiii, " + cr.SendLink.Firstname + " " + cr.SendLink.Lastname,
            Emailid = cr.SendLink.Email,
            Confirmationnumber = cr.SendLink.Phonenumber,
            Requestid = req.Requestid,
            Createdate = DateTime.Now,
            Sentdate = DateTime.Now,
            Isemailsent = true,
        };
        db.Emaillogs.Add(emailLog);

        ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "SendLink", "Send Mail to Patient for Submitting Request");

        await db.SaveChangesAsync();

        TempData["SendLink"] = "Mail Send to Patient for Submitting Request";
        return RedirectToAction("AdminDashboard");
    }

    public IActionResult Logout()
    {
        TempData["LogoutSuccess"] = "Logout Successfully";

        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    //public async Task<IActionResult> AdminDashboard(int page = 1, int pageSize = 3)
    //{

    //    var Newquery = from ReqClient in db.Requestclients
    //                   join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                   where Req.Status == 1 && Req.Isdeleted != true
    //                   select new NewReq()
    //                   {
    //                       Requestclientid = ReqClient.Requestclientid,
    //                       Requestid = Req.Requestid,
    //                       Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                       Firstname = ReqClient.Firstname,
    //                       Lastname = ReqClient.Lastname,
    //                       DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                       Email = ReqClient.Email,
    //                       Requestor = Req.Firstname + Req.Lastname,
    //                       RequesterDate = Req.Createddate,
    //                       Phonenumber = ReqClient.Phonenumber,
    //                       Status = Req.Status,
    //                       Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                       Notes = ReqClient.Notes,
    //                       MobileRequestor = Req.Phonenumber,
    //                       RequestTypeId = Req.Requesttypeid,
    //                   };

    //    var Pendingquery = from ReqClient in db.Requestclients
    //                       join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                       join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
    //                       where Req.Status == 2 && Req.Isdeleted != true
    //                       select new PendingReq()
    //                       {
    //                           Requestid = Req.Requestid,
    //                           Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                           Firstname = ReqClient.Firstname,
    //                           Lastname = ReqClient.Lastname,
    //                           DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                           Email = ReqClient.Email,
    //                           Requestor = Req.Firstname + Req.Lastname,
    //                           RequesterDate = Req.Createddate,
    //                           Phonenumber = ReqClient.Phonenumber,
    //                           Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                           Notes = ReqClient.Notes,
    //                           MobileRequestor = Req.Phonenumber,
    //                           RequestTypeId = Req.Requesttypeid,
    //                           PhysicianId = phy.Physicianid,
    //                           PhysicianName = phy.Firstname,
    //                       };

    //    var Activequery = from ReqClient in db.Requestclients
    //                      join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                      join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
    //                      where Req.Status == 3 && Req.Isdeleted != true
    //                      select new ActiveReq()
    //                      {
    //                          Requestid = Req.Requestid,
    //                          Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                          Firstname = ReqClient.Firstname,
    //                          Lastname = ReqClient.Lastname,
    //                          DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                          Email = ReqClient.Email,
    //                          Requestor = Req.Firstname + Req.Lastname,
    //                          RequesterDate = Req.Createddate,
    //                          Phonenumber = ReqClient.Phonenumber,
    //                          Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                          Notes = ReqClient.Notes,
    //                          MobileRequestor = Req.Phonenumber,
    //                          RequestTypeId = Req.Requesttypeid,
    //                          PhysicianId = phy.Physicianid,
    //                          PhysicianName = phy.Firstname,
    //                      };

    //    var Concludequery = from ReqClient in db.Requestclients
    //                        join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                        join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
    //                        where Req.Status == 4 && Req.Isdeleted != true
    //                        select new ConcludeReq()
    //                        {
    //                            Requestid = Req.Requestid,
    //                            Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                            Firstname = ReqClient.Firstname,
    //                            Lastname = ReqClient.Lastname,
    //                            DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                            Email = ReqClient.Email,
    //                            Requestor = Req.Firstname + Req.Lastname,
    //                            RequesterDate = Req.Createddate,
    //                            Phonenumber = ReqClient.Phonenumber,
    //                            Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                            MobileRequestor = Req.Phonenumber,
    //                            RequestTypeId = Req.Requesttypeid,
    //                            PhysicianId = phy.Physicianid,
    //                            PhysicianName = phy.Firstname,
    //                        };

    //    var ToClosequery = from ReqClient in db.Requestclients
    //                       join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                       join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
    //                       where Req.Status == 5 && Req.Isdeleted != true
    //                       select new ToCloseReq()
    //                       {
    //                           Requestid = Req.Requestid,
    //                           Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                           Firstname = ReqClient.Firstname,
    //                           Lastname = ReqClient.Lastname,
    //                           DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                           Email = ReqClient.Email,
    //                           Requestor = Req.Firstname + Req.Lastname,
    //                           RequesterDate = Req.Createddate,
    //                           Phonenumber = ReqClient.Phonenumber,
    //                           Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                           Notes = ReqClient.Notes,
    //                           State = ReqClient.State,
    //                           MobileRequestor = Req.Phonenumber,
    //                           RequestTypeId = Req.Requesttypeid,
    //                           PhysicianId = phy.Physicianid,
    //                           PhysicianName = phy.Firstname,
    //                       };

    //    var UnPaidquery = from ReqClient in db.Requestclients
    //                      join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
    //                      join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
    //                      where Req.Status == 6 && Req.Isdeleted != true
    //                      select new UnPaidReq()
    //                      {
    //                          Requestid = Req.Requestid,
    //                          Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
    //                          Firstname = ReqClient.Firstname,
    //                          Lastname = ReqClient.Lastname,
    //                          DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
    //                          Email = ReqClient.Email,
    //                          Requestor = Req.Firstname + Req.Lastname,
    //                          RequesterDate = Req.Createddate,
    //                          Phonenumber = ReqClient.Phonenumber,
    //                          Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
    //                          Notes = ReqClient.Notes,
    //                          MobileRequestor = Req.Phonenumber,
    //                          RequestTypeId = Req.Requesttypeid,
    //                          PhysicianId = phy.Physicianid,
    //                          PhysicianName = phy.Firstname,
    //                      };

    //    var combineReqs = new CombineReq();

    //    // Pagination for NewReq
    //    var model1 = Newquery;
    //    var totalCount1 = model1.Count();
    //    var totalPages1 = (int)Math.Ceiling((double)totalCount1 / pageSize);
    //    var items1 = model1.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages1;

    //    // Pagination for PendingReq
    //    var model2 = Pendingquery;
    //    var totalCount2 = model2.Count();
    //    var totalPages2 = (int)Math.Ceiling((double)totalCount2 / pageSize);
    //    var items2 = model2.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages2;

    //    // Pagination for ActiveReq
    //    var model3 = Activequery;
    //    var totalCount3 = model3.Count();
    //    var totalPages3 = (int)Math.Ceiling((double)totalCount3 / pageSize);
    //    var items3 = model3.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages3;

    //    // Pagination for PendingReq
    //    var model4 = Concludequery;
    //    var totalCount4 = model4.Count();
    //    var totalPages4 = (int)Math.Ceiling((double)totalCount4 / pageSize);
    //    var items4 = model4.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages4;

    //    // Pagination for ToCloseReq
    //    var model5 = ToClosequery;
    //    var totalCount5 = model5.Count();
    //    var totalPages5 = (int)Math.Ceiling((double)totalCount5 / pageSize);
    //    var items5 = model5.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages5;

    //    // Pagination for UnpaidReq
    //    var model6 = UnPaidquery;
    //    var totalCount6 = model6.Count();
    //    var totalPages6 = (int)Math.Ceiling((double)totalCount6 / pageSize);
    //    var items6 = model6.Skip((page - 1) * pageSize).Take(pageSize).ToList();

    //    ViewBag.CurrentPage = page;
    //    ViewBag.TotalPages = totalPages6;


    //    combineReqs.CaseTags = await db.Casetags.ToListAsync();
    //    combineReqs.Physicians = await db.Physicians.ToListAsync();
    //    combineReqs.Regions = await db.Regions.ToListAsync();
    //    combineReqs.New = items1;
    //    combineReqs.Pending = items2;
    //    combineReqs.Active = items3;
    //    combineReqs.Conclude = items4;
    //    combineReqs.ToClose = items5;
    //    combineReqs.UnPaid = items6;


    //    return View(combineReqs);
    //}

    public async Task<IActionResult> New()
    {
        ViewBag.New = await db.Requests.Where(x => x.Status == 1 && x.Isdeleted != true).CountAsync();
       
        var Newquery = from ReqClient in db.Requestclients
                       join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                       where Req.Status == 1 && Req.Isdeleted != true
                       select new NewReq()
                       {
                           Requestclientid = ReqClient.Requestclientid,
                           Requestid = Req.Requestid,
                           Fullname = ReqClient.Firstname + " " + ReqClient.Lastname,
                           Firstname = ReqClient.Firstname,
                           Lastname = ReqClient.Lastname,
                           DOB = ReqClient.Intdate + "-" + ReqClient.Strmonth + "-" + ReqClient.Intyear,
                           Email = ReqClient.Email,
                           Requestor = Req.Firstname + Req.Lastname,
                           RequesterDate = Req.Createddate,
                           Phonenumber = ReqClient.Phonenumber,
                           Status = Req.Status,
                           Address = ReqClient.Street + " " + ReqClient.City + " - " + ReqClient.Zipcode + ", " + ReqClient.State,
                           Notes = ReqClient.Notes,
                           MobileRequestor = Req.Phonenumber,
                           RequestTypeId = Req.Requesttypeid,
                       };

        var combineReqs = new CombineReq();

        combineReqs.CaseTags = await db.Casetags.ToListAsync();
        combineReqs.Physicians = await db.Physicians.ToListAsync();
        combineReqs.Regions = await db.Regions.ToListAsync();
        combineReqs.New = Newquery;

        return PartialView("/Views/Shared/_Partials/_New", combineReqs);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

