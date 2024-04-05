using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Xml.Linq;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.Access;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin.Partners;
using DataAccessLayer.ViewModels.Admin.Provider;
using DataAccessLayer.ViewModels.Admin.Records;
using DataAccessLayer.ViewModels.Admin.Scheduling;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace HalloDoc.Controllers;

[CheckAccess("admin-rj")]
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
                           Requestclientid = ReqClient.Requestclientid,
                           Requestid = Req.Requestid,
                           Firstname = ReqClient.Firstname + ReqClient.Lastname,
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
                               RequestTypeId = Req.Requesttypeid,
                               PhysicianId = phy.Physicianid,
                               PhysicianName = phy.Firstname,
                           };

        var Activequery = from ReqClient in db.Requestclients
                          join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                          join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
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
                              RequestTypeId = Req.Requesttypeid,
                              PhysicianId = phy.Physicianid,
                              PhysicianName = phy.Firstname,
                          };

        var Concludequery = from ReqClient in db.Requestclients
                            join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                            join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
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
                                RequestTypeId = Req.Requesttypeid,
                                PhysicianId = phy.Physicianid,
                                PhysicianName = phy.Firstname,
                            };

        var ToClosequery = from ReqClient in db.Requestclients
                           join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                           join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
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
                               RequestTypeId = Req.Requesttypeid,
                               PhysicianId = phy.Physicianid,
                               PhysicianName = phy.Firstname,
                           };

        var UnPaidquery = from ReqClient in db.Requestclients
                          join Req in db.Requests on ReqClient.Requestid equals Req.Requestid
                          join phy in db.Physicians on Req.Physicianid equals phy.Physicianid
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
                              RequestTypeId = Req.Requesttypeid,
                              PhysicianId = phy.Physicianid,
                              PhysicianName = phy.Firstname,
                          };

        var combineReqs = new CombineReq();

        combineReqs.CaseTags = await db.Casetags.ToListAsync();
        combineReqs.Physicians = await db.Physicians.ToListAsync();
        combineReqs.Regions = await db.Regions.ToListAsync();
        combineReqs.New = Newquery;
        combineReqs.Pending = Pendingquery;
        combineReqs.Active = Activequery;
        combineReqs.Conclude = Concludequery;
        combineReqs.ToClose = ToClosequery;
        combineReqs.UnPaid = UnPaidquery;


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

            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }
        else if (mpf.Profile.profilecount == 4)
        {
            var aspnetuser = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

            aspnetuser.Passwordhash = mpf.Profile.Password;

            db.Aspnetusers.Update(aspnetuser);
            await db.SaveChangesAsync();

            return RedirectToAction("MyProfile", new { id = mpf.Profile.Aspnetuserid });
        }

        return View();
    }

    public async Task<IActionResult> Provider(int id)
    {
        var sp = from phy in db.Physicians
                 join reg in db.Regions
                 on phy.Regionid equals reg.Regionid
                 select new subProvider()
                 {
                     Id = phy.Physicianid,
                     Firstname = phy.Firstname,
                     RoleId = phy.Roleid,
                     StatusId = phy.Status,
                     Region = reg.Name,
                 };

        List<int> IsNoti = db.Physiciannotifications.Where(x => x.Isnotificationstopped == true).Select(x => x.Physicianid).ToList();

        var provider = new Providers
        {
            subProvider = sp,
            IsNoti = IsNoti,
            Regions = await db.Regions.ToListAsync()
        };

        return View(provider);
    }

    [HttpPost]
    public async Task<IActionResult> Providers(int id)
    {
        var phyNoti = await db.Physiciannotifications.Where(x => x.Physicianid == id).FirstOrDefaultAsync();

        var pNoti = new Physiciannotification();

        if (phyNoti == null)
        {
            pNoti.Physicianid = id;
            pNoti.Isnotificationstopped = true;

            db.Physiciannotifications.Add(pNoti);
            await db.SaveChangesAsync();

            return RedirectToAction("Provider", new { id = id });
        }
        else if (phyNoti.Isnotificationstopped == false)
        {
            phyNoti.Isnotificationstopped = true;

            db.Physiciannotifications.Update(phyNoti);
            await db.SaveChangesAsync();

            return RedirectToAction("Provider", new { id = id });
        }
        else
        {
            phyNoti.Isnotificationstopped = false;

            db.Physiciannotifications.Update(phyNoti);
            await db.SaveChangesAsync();

            return RedirectToAction("Provider", new { id = id });
        }

    }

    public async Task<IActionResult> EditProvider(int id)
    {
        var phy = await db.Physicians.Where(x => x.Physicianid == id).FirstOrDefaultAsync();
        List<int?> List = await db.Physicianregions.Where(x => x.Physicianid == phy.Physicianid).Select(x => x.Regionid).ToListAsync();
        var asp = await db.Aspnetusers.Where(x => x.Id == phy.Aspnetuserid).FirstOrDefaultAsync();
        var pro = new Providers();
        var cp = new CreateProvider();

        cp.Aspnetuserid = Convert.ToString(id);
        cp.Physicianid = phy.Physicianid;
        cp.UserName = asp.Username;
        cp.Firstname = phy.Firstname;
        cp.Lastname = phy.Lastname;
        cp.Email = phy.Email;
        cp.Mobile = phy.Mobile;
        cp.MedicalLicense = phy.Medicallicense;
        cp.NPInumber = phy.Npinumber;
        cp.SynEmail = phy.Syncemailaddress;
        cp.Address1 = phy.Address1;
        cp.Address2 = phy.Address2;
        cp.City = phy.City;
        cp.Zipcode = phy.Zip;
        cp.AltMobile = phy.Altphone;
        cp.BusinessName = phy.Businessname;
        cp.BusinessWebsite = phy.Businesswebsite;
        cp.AdminNotes = phy.Adminnotes;
        pro.Regions = db.Regions.ToList();
        pro.Roles = db.Roles.ToList();
        pro.List = List;
        cp.Status = phy.Status;
        cp.Roleid = phy.Roleid;
        cp.IsAgreementDoc = phy.Isagreementdoc;
        cp.IsBackgroundCheck = phy.Isbackgrounddoc;
        cp.IsDisclosure = phy.Isnondisclosuredoc;
        cp.IsHippa = phy.Iscredentialdoc;
        cp.IsLicenseDoc = phy.Islicensedoc;
        pro.CProvider = cp;

        return View(pro);
    }

    [HttpPost]
    public async Task<IActionResult> EditProvider(Providers data)
    {
        if (data.CProvider.providercount == 1)
        {
            var asp = await db.Aspnetusers.Where(x => x.Id == data.CProvider.Aspnetuserid).SingleOrDefaultAsync();

            asp.Username = data.CProvider.UserName;
            asp.Passwordhash = data.CProvider.Password;
            asp.Modifieddate = DateTime.Now;
            asp.Email = data.CProvider.Email;

            db.Aspnetusers.Update(asp);
            await db.SaveChangesAsync();

            var cp = await db.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

            cp.Roleid = data.CProvider.Roleid;
            cp.Status = data.CProvider.Status;

            db.Physicians.Update(cp);
            await db.SaveChangesAsync();

            return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });

        }
        else if (data.CProvider.providercount == 2)
        {
            var cp = await db.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

            cp.Firstname = data.CProvider.Firstname;
            cp.Lastname = data.CProvider.Lastname;
            cp.Email = data.CProvider.Email;
            cp.Syncemailaddress = data.CProvider.SynEmail;
            cp.Mobile = data.CProvider.Mobile;
            cp.Medicallicense = data.CProvider.MedicalLicense;
            cp.Npinumber = data.CProvider.NPInumber;
            cp.Modifiedby = data.CProvider.Aspnetuserid;
            cp.Modifieddate = DateTime.Now;

            db.Physicians.Update(cp);
            await db.SaveChangesAsync();

            List<int> List = data.CProvider.CheckBoxList.Split(", ").Select(int.Parse).ToList();

            db.Physicianregions.RemoveRange(db.Physicianregions.Where(z => z.Physicianid == data.CProvider.Physicianid));
            await db.SaveChangesAsync();

            foreach (int x in List)
            {

                var ar = new Physicianregion()
                {
                    Regionid = x,
                    Physicianid = cp.Physicianid
                };

                db.Physicianregions.Add(ar);
                await db.SaveChangesAsync();

            }

            return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
        }

        else if (data.CProvider.providercount == 3)
        {
            var phyCount = await db.Physicians.CountAsync();
            var cp = new Physician();

            cp.Address1 = data.CProvider.Address1;
            cp.Address2 = data.CProvider.Address2;
            cp.City = data.CProvider.City;
            cp.Zip = data.CProvider.Zipcode;
            cp.Createdby = data.CProvider.Aspnetuserid;
            cp.Createddate = DateTime.Now;
            cp.Regionid = data.CProvider.Regionid;

            db.Physicians.Update(cp);
            await db.SaveChangesAsync();

            return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
        }

        else if (data.CProvider.providercount == 4)
        {
            var phyCount = await db.Physicians.CountAsync();
            var cp = new Physician();

            cp.Businessname = data.CProvider.BusinessName;
            cp.Businesswebsite = data.CProvider.BusinessWebsite;
            cp.Adminnotes = data.CProvider.AdminNotes;

            db.Physicians.Update(cp);
            await db.SaveChangesAsync();

            return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
        }
        else
        {
            return View();
        }
    }

    public async Task<IActionResult> CreateProvider(int aspid)
    {
        var phy = await db.Physicians.CountAsync();
        var cp = new CreateProvider();
        var pro = new Providers();

        cp.Physicianid = phy + 1;
        cp.Aspnetuserid = Convert.ToString(aspid);
        pro.Regions = await db.Regions.ToListAsync();
        pro.Roles = await db.Roles.ToListAsync();
        pro.CProvider = cp;

        return View(pro);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProvider(CreateProvider data)
    {
        var aspCount = await db.Aspnetusers.CountAsync();
        var asp = new Aspnetuser();

        asp.Id = Convert.ToString(aspCount + 1);
        asp.Username = data.UserName;
        asp.Passwordhash = data.Password;
        asp.Createddate = DateTime.Now;
        asp.Email = data.Email;

        db.Aspnetusers.Add(asp);
        await db.SaveChangesAsync();

        var phyCount = await db.Physicians.CountAsync();
        var cp = new Physician();

        cp.Physicianid = phyCount + 1;
        cp.Aspnetuserid = data.Aspnetuserid;
        cp.Roleid = data.Roleid;
        cp.Firstname = data.Firstname;
        cp.Lastname = data.Lastname;
        cp.Email = data.Email;
        cp.Mobile = data.Mobile;
        cp.Medicallicense = data.MedicalLicense;
        cp.Npinumber = data.NPInumber;
        cp.Address1 = data.Address1;
        cp.Address2 = data.Address2;
        cp.City = data.City;
        cp.Zip = data.Zipcode;
        cp.Createdby = data.Aspnetuserid;
        cp.Createddate = DateTime.Now;
        cp.Regionid = data.Regionid;
        cp.Businessname = data.BusinessName;
        cp.Businesswebsite = data.BusinessWebsite;
        cp.Adminnotes = data.AdminNotes;

        db.Physicians.Add(cp);
        await db.SaveChangesAsync();

        List<int> List = data.CheckBoxList.Split(", ").Select(int.Parse).ToList();

        foreach (int x in List)
        {
            var ar = new Physicianregion()
            {
                Regionid = x,
                Physicianid = cp.Physicianid
            };

            db.Physicianregions.Add(ar);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("Provider");
    }

    public async Task<IActionResult> Scheduling()
    {
        var sch = new Scheduling()
        {
            Regions = await db.Regions.ToListAsync(),
            Physicians = await db.Physicians.ToListAsync()
        };

        return View(sch);
    }

    public async Task<IActionResult> Day()
    {
        var sch = new Scheduling()
        {
            Physicians = await db.Physicians.ToListAsync()
        };

        return PartialView("/Views/Admin/_Day.cshtml",sch);
    } 
    
    public async Task<IActionResult> Week()
    {
        var sch = new Scheduling()
        {
            Physicians = await db.Physicians.ToListAsync()
        };

        return PartialView("/Views/Admin/_Week.cshtml",sch);
    }
    
    public async Task<IActionResult> Month()
    {
        return PartialView("/Views/Admin/_Month.cshtml");
    }

    public async Task<IActionResult> ProviderLocation()
    {
        return View();
    }

    public async Task<IActionResult> Partners()
    {
        var prtn = from hp in db.Healthprofessionals
                   join hpt in db.Healthprofessionaltypes
                   on hp.Profession equals hpt.Healthprofessionalid
                   where hp.Isdeleted != true
                   select new Partners()
                   {
                       Vendorid = hp.Vendorid,
                       BusinessName = hp.Vendorname,
                       Email = hp.Email,
                       PhoneNum = hp.Phonenumber,
                       BusinessContact = hp.Businesscontact,
                       FaxNum = hp.Faxnumber,
                       Profession = hpt.Professionname,
                   };

        var main = new PartnerMain();

        main.Partners = prtn;
        main.HealthProfessionType = db.Healthprofessionaltypes.ToList();

        return View(main);
    }

    [HttpGet]
    public async Task<IActionResult> Business()
    {
        var main = new PartnerMain();

        main.Region = await db.Regions.ToListAsync();
        main.HealthProfessionType = await db.Healthprofessionaltypes.ToListAsync();

        return View(main);
    }

    [HttpPost]
    public async Task<IActionResult> Business(PartnerMain pm)
    {
        if (!ModelState.IsValid)
        {
            var hp = new Healthprofessional();
            var hpCount = await db.Healthprofessionals.CountAsync();

            hp.Vendorid = hpCount + 1;
            hp.Vendorname = pm.CreateBusiness.BusinessName;
            hp.Profession = pm.CreateBusiness.Profession;
            hp.Email = pm.CreateBusiness.Email;
            hp.Createddate = DateTime.Now;
            hp.Faxnumber = pm.CreateBusiness.Faxnumber;
            hp.Phonenumber = pm.CreateBusiness.PhoneNumber;
            hp.Businesscontact = pm.CreateBusiness.Businesscontact;
            hp.Address = pm.CreateBusiness.Street + ", " + pm.CreateBusiness.City + " - " + pm.CreateBusiness.Zipcode + pm.CreateBusiness.Region;
            hp.City = pm.CreateBusiness.City;
            hp.State = pm.CreateBusiness.Region;
            hp.Zip = pm.CreateBusiness.Zipcode;


            db.Healthprofessionals.Add(hp);
            await db.SaveChangesAsync();

            return RedirectToAction("Partners");
        }
        else
        {
            return BadRequest("Not Valid State");
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditBusiness(int id)
    {
        var hp = await db.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();
        var pm = new PartnerMain();
        var cb = new CreateBusiness();

        cb.Vendorid = id;
        cb.BusinessName = hp.Vendorname;
        cb.PhoneNumber = hp.Phonenumber;
        cb.Email = hp.Email;
        cb.Faxnumber = hp.Faxnumber;
        cb.Businesscontact = hp.Businesscontact;
        cb.Profession = hp.Profession;
        cb.Street = hp.Address.Split(", ")[0];
        cb.City = hp.City;
        cb.Region = hp.State;
        cb.Zipcode = hp.Zip;
        pm.CreateBusiness = cb;
        pm.HealthProfessionType = db.Healthprofessionaltypes.ToList();
        pm.Region = db.Regions.ToList();

        return View(pm);
    }

    [HttpPost]
    public async Task<IActionResult> EditBusiness(PartnerMain pm)
    {
        var hp = await db.Healthprofessionals.Where(x => x.Vendorid == pm.CreateBusiness.Vendorid).SingleOrDefaultAsync();

        hp.Vendorname = pm.CreateBusiness.BusinessName;
        hp.Profession = pm.CreateBusiness.Profession;
        hp.Email = pm.CreateBusiness.Email;
        hp.Phonenumber = pm.CreateBusiness.PhoneNumber;
        hp.Faxnumber = pm.CreateBusiness.Faxnumber;
        hp.Businesscontact = pm.CreateBusiness.Businesscontact;
        hp.Address = pm.CreateBusiness.Street + ", " + pm.CreateBusiness.City + " - " + pm.CreateBusiness.Zipcode + ", " + pm.CreateBusiness.Region;
        hp.City = pm.CreateBusiness.City;
        hp.State = pm.CreateBusiness.Region;
        hp.Zip = pm.CreateBusiness.Zipcode;

        db.Healthprofessionals.Update(hp);
        await db.SaveChangesAsync();

        return RedirectToAction("EditBusiness", new { id = pm.CreateBusiness.Vendorid });
    }

    public async Task<IActionResult> DeleteBusiness(int id)
    {
        var hp = await db.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();

        hp.Isdeleted = true;

        db.Healthprofessionals.Update(hp);
        await db.SaveChangesAsync();

        return RedirectToAction("Partners");
    }

    public async Task<IActionResult> Access()
    {
        var ea = from role in db.Roles
                 select new AccessList
                 {
                     Roleid = role.Roleid,
                     Name = role.Name,
                     AccId = role.Accounttype,
                     Createddate = role.Createddate,
                 };


        var access = new Access()
        {
            AccessList = ea,
            Roles = db.Roles.ToList(),
            accountType = db.Accounttypes.ToList(),
        };

        return View(access);
    }

    public async Task<IActionResult> CreateAccess()
    {
        var access = new Access();

        access.accountType = await db.Accounttypes.ToListAsync();
        access.menu = await db.Menus.ToListAsync();

        return View(access);
    }

    public async Task<IActionResult> CreateAccessList(int accountType)
    {
        var menu = await db.Menus.Where(x => x.Accounttype == accountType).ToListAsync();

        return Json(menu);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccess(string checkBox, short accId, string name, int userid)
    {
        var aspuserid = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(userid)).FirstOrDefaultAsync();

        var role = new Role();

        role.Name = name;
        role.Accounttype = accId;
        role.Createddate = DateTime.Now;
        role.Isdeleted = false;
        role.Createdby = aspuserid.Username;

        db.Roles.Add(role);
        await db.SaveChangesAsync();

        List<int> List = checkBox.Split(", ").Select(int.Parse).ToList();

        foreach (int x in List)
        {
            var roleMenu = new Rolemenu()
            {
                Roleid = role.Roleid,
                Menuid = x
            };

            db.Rolemenus.Add(roleMenu);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("Access");
    }

    [HttpGet]
    public async Task<IActionResult> EditAccess(int id)
    {
        var role = await db.Roles.Where(x => x.Roleid == id).FirstOrDefaultAsync();
        List<int?> roleList = await db.Rolemenus.Where(x => x.Roleid == id).Select(y => y.Menuid).ToListAsync();
        var access = new Access();
        var ca = new CreateAccess();

        access.accountType = db.Accounttypes.ToList();
        access.menu = db.Menus.ToList();
        ca.Roleid = role.Roleid;
        ca.Name = role.Name;
        ca.AccId = role.Accounttype;
        access.CreateAccess = ca;
        access.List = roleList;

        return View(access);
    }

    [HttpPost]
    public async Task<IActionResult> EditAccess(Access acc)
    {
        var role = await db.Roles.Where(x => x.Roleid == acc.CreateAccess.Roleid).SingleOrDefaultAsync();

        role.Name = acc.CreateAccess.Name;
        role.Modifiedby = acc.CreateAccess.Username;
        role.Modifieddate = DateTime.Now;
        role.Accounttype = acc.CreateAccess.AccId;
        role.Isdeleted = false;

        db.Roles.Update(role);
        await db.SaveChangesAsync();


        List<int> List = acc.CreateAccess.CheckBoxList.Split(", ").Select(int.Parse).ToList();

        db.Rolemenus.RemoveRange(db.Rolemenus.Where(z => z.Roleid == acc.CreateAccess.Roleid));
        await db.SaveChangesAsync();

        foreach (int x in List)
        {
            var ar = new Rolemenu()
            {
                Menuid = x,
                Roleid = acc.CreateAccess.Roleid
            };

            db.Rolemenus.Add(ar);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
    }

    public async Task<IActionResult> DeleteAccess(int id)
    {
        db.Rolemenus.RemoveRange(db.Rolemenus.Where(z => z.Roleid == id));
        await db.SaveChangesAsync();

        db.Roles.RemoveRange(db.Roles.Where(z => z.Roleid == id));
        await db.SaveChangesAsync();

        return RedirectToAction("Access");
    }

    public async Task<IActionResult> AdminAccount()
    {
        var access = new Access();

        access.Regions = await db.Regions.ToListAsync();
        access.Roles = await db.Roles.ToListAsync();

        return View(access);
    }

    [HttpPost]
    public async Task<IActionResult> AdminAccount(AdminAccount data)
    {
        var adminCount = await db.Admins.CountAsync();
        var aspCount = await db.Aspnetusers.CountAsync();
        var admin = new Admin();
        var asp = new Aspnetuser();

        asp.Id = Convert.ToString(aspCount + 1);
        asp.Username = data.UserName;
        asp.Passwordhash = data.Password;
        asp.Createddate = DateTime.Now;
        asp.Email = data.Email;

        db.Aspnetusers.Add(asp);
        await db.SaveChangesAsync();

        admin.Adminid = adminCount + 1;
        admin.Aspnetuserid = data.Aspnetuserid;
        admin.Roleid = data.Roleid;
        admin.Firstname = data.Firstname;
        admin.Lastname = data.Lastname;
        admin.Email = data.Email;
        admin.Mobile = data.Mobile;
        admin.Address1 = data.Address1;
        admin.Address2 = data.Address2;
        admin.City = data.City;
        admin.Zip = data.Zipcode;
        admin.Createdby = data.Aspnetuserid;
        admin.Createddate = DateTime.Now;
        admin.Regionid = data.Regionid;

        db.Admins.Add(admin);
        await db.SaveChangesAsync();

        List<int> List = data.CheckBoxList.Split(", ").Select(int.Parse).ToList();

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

        return RedirectToAction("AdminDashboard");
    }

    public async Task<IActionResult> SearchRecords()
    {
        var data = from req in db.Requests
                   join reqcli in db.Requestclients
                   on req.Requestid equals reqcli.Requestid
                   join s in db.Statuses
                   on req.Status equals s.Id
                   join phy in db.Physicians
                   on req.Physicianid equals phy.Physicianid
                   into phyName
                   from z in phyName.DefaultIfEmpty()
                   join reqNote in db.Requestnotes
                   on req.Requestid equals reqNote.Requestid
                   into notes
                   from x in notes.DefaultIfEmpty()
                   select new SearchRecords
                   {
                       Requestid = req.Requestid,
                       PatientName = reqcli.Firstname + reqcli.Lastname,
                       DateOfService = req.Createddate,
                       Email = req.Email,
                       PhoneNumber = reqcli.Phonenumber,
                       Address = reqcli.Street + ", " + reqcli.City + ", " + reqcli.State,
                       ZipCode = reqcli.Zipcode,
                       RequestStatus = s.Name,
                       PhysicianName = z.Firstname,
                       PhysicianNote = x.Physiciannotes,
                       AdminNote = x.Adminnotes,
                       PatientNote = reqcli.Notes,

                   };

        var rec = new Records()
        {
            Status = db.Statuses.OrderBy(x => x.Id).ToList(),
            Requesttype = db.Requesttypes.OrderBy(x => x.Requesttypeid).ToList(),
            SearchRecord = data,
        };

        return View(rec);
    }

    public async Task<IActionResult> EmailLogs()
    {
        return View();
    }

    public async Task<IActionResult> SMSLogs()
    {
        return View();
    }

    public async Task<IActionResult> PatientHistory()
    {
        var req = from r in db.Requests
                  select new PatientHistory
                  {
                      Requestid = r.Requestid,
                      Firstname = r.Firstname,
                      Lastname = r.Lastname,
                      Email = r.Email,
                      PhoneNumber = r.Phonenumber,
                  };

        return View(req);
    }

    public async Task<IActionResult> PatientRecords()
    {
        var req = from r in db.Requests
                  join s in db.Statuses
                  on r.Status equals s.Id
                  join reqtype in db.Requesttypes
                  on r.Requesttypeid equals reqtype.Requesttypeid
                  join p in db.Physicians
                  on r.Physicianid equals p.Physicianid
                  into phyId
                  from x in phyId.DefaultIfEmpty()
                  select new PatientRecords
                  {
                      Requestid = r.Requestid,
                      Requesttype = reqtype.Name,
                      Confirmationnumber = r.Confirmationnumber,
                      Createddate = r.Createddate,
                      Email = r.Email,
                      Firstname = r.Firstname,
                      Physician = x.Firstname,
                      Status = s.Name,
                  };

        return View(req);
    }

    public async Task<IActionResult> BlockedHistory()
    {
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

        return RedirectToAction("AdminDashboard");

    }

    [HttpGet]
    public async Task<IActionResult> ViewCase(int id)
    {
        var Req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        ViewBag.ReqStatus = Req.Status;
        ViewBag.ReqTypeId = Req.Requesttypeid;

        var ReqClient = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();
        var viewCase = new ViewCase();

        viewCase.Physicians = db.Physicians.ToList();
        viewCase.Regions = db.Regions.ToList();
        viewCase.CaseTags = db.Casetags.ToList();
        viewCase.Requestid = id;
        viewCase.Requestclientid = ReqClient.Requestclientid;
        viewCase.Notes = ReqClient.Notes;
        viewCase.Firstname = ReqClient.Firstname;
        viewCase.Lastname = ReqClient.Lastname;
        viewCase.Email = ReqClient.Email;
        viewCase.Phonenumber = ReqClient.Phonenumber;
        viewCase.Address = ReqClient.Street + ReqClient.City + " - " + ReqClient.Zipcode;
        viewCase.Region = ReqClient.State;

        return View(viewCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewCase(int id, ViewCase viewuser)
    {
        var ReqClient = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        if (ReqClient != null)
        {
            ReqClient.Phonenumber = viewuser.Phonenumber;
            ReqClient.Email = viewuser.Email;

            db.Requestclients.Update(ReqClient);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("ViewCase", new { id = id });
    }

    [HttpGet]
    public async Task<IActionResult> ViewNotes(int id)
    {
        var viewNotes = await db.Requestnotes.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        var notes = new ViewNotes();
        var statuslog = await db.Requeststatuslogs.Where(x => x.Requestid == id).FirstOrDefaultAsync();

        if (viewNotes != null)
        {
            notes.Administrativenotes = statuslog.Notes;
            notes.Requestid = id;
            notes.Adminnotes = viewNotes.Adminnotes;
            notes.Createdby = viewNotes.Createdby;
            notes.Createddate = viewNotes.Createddate;
            notes.Intdate = viewNotes.Intdate;
            notes.Intyear = viewNotes.Intyear;
            notes.Ip = viewNotes.Ip;
            notes.Modifiedby = viewNotes.Modifiedby;
            notes.Modifieddate = viewNotes.Modifieddate;
            notes.Physiciannotes = viewNotes.Physiciannotes;
            notes.Requestnotesid = viewNotes.Requestnotesid;
        }

        return View(notes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewNotes(int id, ViewNotes data)
    {
        var ReqClient = await db.Requestnotes.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        if (ReqClient == null)
        {
            int count = await db.Requestnotes.CountAsync();
            var x = new Requestnote()
            {
                Requestnotesid = count + 1,
                Requestid = id,
                Createdby = "Admin",
                Createddate = DateTime.Now,
                Adminnotes = data.Adminnotes,
            };

            db.Requestnotes.Add(x);
            await db.SaveChangesAsync();

            return RedirectToAction("ViewNotes", new { id = id });
        }
        else
        {
            ReqClient.Adminnotes = data.Adminnotes;

            db.Requestnotes.Update(ReqClient);
            await db.SaveChangesAsync();

            return RedirectToAction("ViewNotes", "Admin");
        }
    }

    [HttpPost]
    public async Task<IActionResult> AssignCase(int id, string text, string region, int phy)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
        var ReqClientId = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        var ReqNote = new Requestnote();
        var statusLog = new Requeststatuslog();

        if (ReqID != null)
        {
            ReqID.Status = 2;
            ReqID.Physicianid = phy;
            ReqID.Modifieddate = DateTime.Now;

            db.Requests.Update(ReqID);
            await db.SaveChangesAsync();


            statusLog.Requestid = id;
            statusLog.Status = 2;
            statusLog.Createddate = DateTime.Now;
            statusLog.Notes = "Admin assign to provider at " + statusLog.Createddate;

            db.Requeststatuslogs.Add(statusLog);
            await db.SaveChangesAsync();


            ReqClientId.State = region;

            db.Requestclients.Update(ReqClientId);
            await db.SaveChangesAsync();


            ReqNote.Adminnotes = text;
            ReqNote.Requestid = id;
            ReqNote.Createdby = "admin-rj";
            ReqNote.Createddate = DateTime.Now;

            db.Requestnotes.Add(ReqNote);
            await db.SaveChangesAsync();

            return RedirectToAction("AdminDashboard")
                ;
        }
        else
        {
            return RedirectToAction("AdminDashboard");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CancelCase(int id, string text, string select)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        var ReqClientId = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        var statusLog = new Requeststatuslog();

        if (ReqID != null)
        {
            ReqID.Status = 5;
            ReqID.Casetag = select;

            db.Requests.Update(ReqID);
            await db.SaveChangesAsync();

            statusLog.Requestid = id;
            statusLog.Status = 5;
            statusLog.Createddate = DateTime.Now;
            statusLog.Notes = "Admin transferred to provider at " + statusLog.Createddate;

            db.Requeststatuslogs.Add(statusLog);
            await db.SaveChangesAsync();

            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return RedirectToAction("AdminDashboard");
        }
    }

    [HttpGet]
    public async Task<IActionResult> BloackCase(int id)
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> BlockCase(int id, string text)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
        var caseTag = new Casetag();

        if (ReqID != null)
        {
            ReqID.Status = 7;

            db.Requests.Update(ReqID);
            await db.SaveChangesAsync();

            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return RedirectToAction("AdminDashboard");
        }

    }

    [HttpGet]
    public async Task<IActionResult> ViewUploads(int id)
    {
        Requestclient reqCli = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        List<Requestwisefile> reqFile = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

        ViewUpload data = new ViewUpload()
        {
            Firstname = reqCli.Firstname + " " + reqCli.Lastname,
            Requestid = reqCli.Requestid,
            requestwisefiles = reqFile,
        };

        ViewBag.ID = id;

        return View(data);
    }

    public async Task<IActionResult> DeleteFile(int id, string fileName)
    {
        var filePath = "wwwroot/Files/" + fileName;

        try
        {
            var result = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Filename == fileName && x.Isdeleted != true).FirstOrDefaultAsync();

            if (result != null)
            {
                result.Isdeleted = true;
                await db.SaveChangesAsync();
            }

            return RedirectToAction("ViewUploads", new { id = id, });

        }
        catch (Exception e)
        {
            return StatusCode(500, $"An Error : {e.Message}");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Orders()
    {
        var orders = new Orders();

        orders.HealthProfessionType = db.Healthprofessionaltypes.ToList();
        orders.HealthProfession = db.Healthprofessionals.ToList();

        return View(orders);
    }

    [HttpPost]
    public async Task<IActionResult> Orderss(string ProfessionType, string vendorName)
    {
        if (ProfessionType != null)
        {
            var Orders = new Orderdetail();

            var ProfessionTypeId = await db.Healthprofessionaltypes.Where(x => x.Professionname == ProfessionType).FirstOrDefaultAsync();
            var vendors = await db.Healthprofessionals.Where(x => x.Profession == ProfessionTypeId.Healthprofessionalid).Select(x => x.Vendorname).ToListAsync();

            return Json(vendors);
        }
        else
        {
            var order = new Orders();

            var data = await db.Healthprofessionals.Where(x => x.Vendorname == vendorName).FirstOrDefaultAsync();

            order.Faxnumber = data.Faxnumber;
            order.Email = data.Email;
            order.Businesscontact = data.Businesscontact;

            return Json(order);
        }

    }

    [HttpPost]
    public async Task<IActionResult> Orders(int id, Orders data)
    {
        var x = await db.Healthprofessionals.Where(x => x.Vendorname == data.VendorName).FirstOrDefaultAsync();
        var y = new Orderdetail();

        y.Requestid = id;
        y.Vendorid = x.Vendorid;
        y.Email = data.Email;
        y.Businesscontact = data.Businesscontact;
        y.Faxnumber = data.Faxnumber;
        y.Createddate = DateTime.Now;
        y.Prescription = data.Prescription;
        y.Noofrefill = data.Noofrefill;

        db.Orderdetails.Add(y);
        await db.SaveChangesAsync();

        return RedirectToAction("AdminDashboard");


    }
    [HttpPost]
    public async Task<IActionResult> TransferCase(int id, string text, string select1, string select2)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        var ReqClientId = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        var statusLog = new Requeststatuslog();

        if (ReqID != null)
        {
            statusLog.Requestid = id;
            statusLog.Status = 2;
            statusLog.Createddate = DateTime.Now;
            statusLog.Notes = "Admin transferred to provider" + select2 + " at " + statusLog.Createddate;

            db.Requeststatuslogs.Add(statusLog);
            await db.SaveChangesAsync();

            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return RedirectToAction("AdminDashboard");
        }
    }

    [HttpPost]
    public async Task<IActionResult> ClearCase(int id)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
        var statusLog = new Requeststatuslog();

        if (ReqID != null)
        {
            ReqID.Status = 5;

            db.Requests.Update(ReqID);
            await db.SaveChangesAsync();

            statusLog.Requestid = id;
            statusLog.Status = 5;
            statusLog.Createddate = DateTime.Now;
            statusLog.Notes = "Admin clear case at " + statusLog.Createddate;

            db.Requeststatuslogs.Add(statusLog);
            await db.SaveChangesAsync();

            return RedirectToAction("AdminDashboard");
        }
        else
        {
            return RedirectToAction("AdminDashboard");
        }
    }

    public async Task<IActionResult> SendAgreementCase(int id)
    {
        var Req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        ViewBag.RequestTypeId = Req.Requesttypeid;

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> EncounterCase(int id)
    {
        var data = new EncounterCase();
        var req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        var reqclient = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();

        data.FirstName = req.Firstname;
        data.LastName = req.Lastname;
        data.Email = req.Email;
        data.PhoneNumber = req.Phonenumber;
        data.Date = DateTime.Now;
        data.Location = reqclient.Street + ", " + reqclient.City + ", " + reqclient.State + " - " + reqclient.Zipcode;

        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> EncounterCase(int id, EncounterCase data)
    {
        var req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        var reqclient = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        var encounter = new Encounterformdetail();


        encounter.Requestid = id;
        encounter.Requestclientid = reqclient.Requestclientid;
        encounter.Abd = data.ABD;
        encounter.Allergies = data.Allergies;
        encounter.BpD = data.BloodPressureD;
        encounter.BpS = data.BloodPressureS;
        encounter.Chest = data.Chest;
        encounter.Cv = data.CV;
        encounter.Diagnosis = data.Diagnosis;
        encounter.Extr = data.Extr;
        encounter.Heent = data.Heent;
        encounter.Hr = data.Hr;
        encounter.Injuryhistory = data.HistoryOfP;
        encounter.Medicalhistory = data.HistoryOfMedical;
        encounter.Medicationdispensed = data.MedicationsDispensed;
        encounter.Medications = data.Medications;
        encounter.Neuro = data.Neuro;
        encounter.Other = data.Other;
        encounter.O2 = data.O2;
        encounter.Pain = data.Pain;
        encounter.Rr = data.Rr;
        encounter.Procedure = data.Procedures;
        encounter.Skin = data.Skin;
        encounter.Temp = data.Temp;
        encounter.Treatmentplan = data.Treatment;

        db.Encounterformdetails.Add(encounter);
        await db.SaveChangesAsync();

        return RedirectToAction("AdminDashboard");
    }

    [HttpGet]
    public async Task<IActionResult> CloseCase(int id)
    {
        Requestclient reqCli = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
        List<Requestwisefile> reqFile = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

        CloseCase data = new CloseCase();
        if (reqCli != null)
        {
            data.FirstName = reqCli.Firstname;
            data.LastName = reqCli.Lastname;
            data.PhoneNumber = reqCli.Phonenumber;
            data.Email = reqCli.Email;
            data.Requestid = reqCli.Requestid;
            data.requestwisefiles = reqFile;
        }
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> CloseCase(int id, CloseCase data)
    {
        var reqcli = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        reqcli.Phonenumber = data.PhoneNumber;
        reqcli.Email = data.Email;

        db.Requestclients.Update(reqcli);
        await db.SaveChangesAsync();

        return RedirectToAction("CloseCase", new { id = id });
    }

    [HttpPost]
    public async Task<IActionResult> CloseTheCase(int id)
    {
        var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

        if (ReqID != null)
        {
            ReqID.Status = 6;

            db.Requests.Update(ReqID);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("CloseCase", new { id = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdminUpload(IFormFile Filename, int Requestid)
    {
        if (Filename != null && Filename.Length > 0)
        {
            var file = await db.Requestwisefiles.Where(x => x.Requestid == Requestid
                        && x.Filename == Filename.FileName).FirstOrDefaultAsync();

            var fileName = Path.GetFileNameWithoutExtension(Filename.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "UploadFiles", fileName);

            if (file == null)
            {
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Filename.CopyTo(fileStream);
                }

                var ReqFile = new Requestwisefile()
                {
                    Requestid = Requestid,
                    Filename = Filename.FileName,
                    Createddate = DateTime.Now,
                };

                db.Requestwisefiles.Add(ReqFile);
                await db.SaveChangesAsync();
            }
            else if (file.Isdeleted == true)
            {
                var ReqFile = new Requestwisefile()
                {
                    Createddate = DateTime.Now,
                    Requestid = Requestid,
                    Filename = fileName + "-Updated",
                    Isdeleted = false,
                };

                db.Requestwisefiles.Add(ReqFile);
                await db.SaveChangesAsync();
            }
        }
        return RedirectToAction("ViewUploads", new { id = Requestid });

    }

    public async Task<IActionResult> PhysicianUpload(IFormFile Filename, int Physicianid)
    {
        if (Filename != null && Filename.Length > 0)
        {
            var file = await db.Physicianfiles.Where(x => x.Physicianid == Physicianid
                        && x.Filename == Filename.FileName).FirstOrDefaultAsync();

            var fileName = Path.GetFileNameWithoutExtension(Filename.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "PhyFiles", fileName);

            if (file == null)
            {
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Filename.CopyTo(fileStream);
                }


                var phyFile = new Physicianfile()
                {
                    Physicianid = Physicianid,
                    Filename = Filename.FileName,
                    Createddate = DateTime.Now,
                    Aspnetuserid = "3",
                };

                db.Physicianfiles.Add(phyFile);
                await db.SaveChangesAsync();
            }

            return Ok();
        }
        return BadRequest("Failed");
    }

    public async Task<IActionResult> OnBoardingUpload(IFormFile Filename, int Physicianid, int OnBoard)
    {
        if (Filename != null && Filename.Length > 0)
        {
            var file = await db.Onboardingfiles.Where(x => x.Physicianid == Physicianid
                        && x.Filename == Filename.FileName).FirstOrDefaultAsync();

            var fileName = Path.GetFileNameWithoutExtension(Filename.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "OnBoardingFile", fileName);

            if (file == null)
            {
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Filename.CopyTo(fileStream);
                }

                if (OnBoard == 1)
                {
                    var phy = await db.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                    phy.Isagreementdoc = true;

                    db.Physicians.Update(phy);
                    await db.SaveChangesAsync();
                }
                else if (OnBoard == 2)
                {
                    var phy = await db.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                    phy.Isbackgrounddoc = true;

                    db.Physicians.Update(phy);
                    await db.SaveChangesAsync();
                }
                else if (OnBoard == 3)
                {
                    var phy = await db.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                    phy.Iscredentialdoc = true;

                    db.Physicians.Update(phy);
                    await db.SaveChangesAsync();
                }
                else if (OnBoard == 4)
                {
                    var phy = await db.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                    phy.Isnondisclosuredoc = true;

                    db.Physicians.Update(phy);
                    await db.SaveChangesAsync();
                }
                else if (OnBoard == 5)
                {
                    var phy = await db.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                    phy.Islicensedoc = true;

                    db.Physicians.Update(phy);
                    await db.SaveChangesAsync();
                }

                var phyFile = new Onboardingfile()
                {
                    Physicianid = Physicianid,
                    Filename = Filename.FileName,
                    Filetype = OnBoard,
                };

                db.Onboardingfiles.Add(phyFile);
                await db.SaveChangesAsync();
            }

            return Ok();
        }
        return BadRequest("Failed");
    }

    public async Task<IActionResult> ViewDoc(int OnBoard, int Physicianid)
    {
        var phyFile = await db.Onboardingfiles.Where(x => x.Physicianid == Physicianid && x.Filetype == OnBoard).Select(x => x.Filename).FirstOrDefaultAsync();

        if (phyFile != null)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "OnBoardingFile", phyFile);

            return Json(FilePath);
        }
        return View();
    }

    public IActionResult DownloadFile(string filename)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
        return PhysicalFile(path, "application/jpg", filename);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("LoginPage", "Login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

