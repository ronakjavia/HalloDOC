using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin.Provider;
using DataAccessLayer.ViewModels.Admin.Scheduling;
using GoogleMaps.LocationServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminProviderController : Controller
    {
        private readonly HalloDocDbContext db;
        private readonly EmailConfiguration ec;

        public AdminProviderController(HalloDocDbContext db, EmailConfiguration ec)
        {
            this.db = db;
            this.ec = ec;
        }

        public async Task<IActionResult> Provider()
        {
            var sp = from phy in db.Physicians
                     join reg in db.Regions
                     on phy.Regionid equals reg.Regionid
                     where phy.Isdeleted != true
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

                TempData["Provider"] = "Notification Stopped Successfully";
                return RedirectToAction("Provider", new { id = id });
            }
            else if (phyNoti.Isnotificationstopped == false)
            {
                phyNoti.Isnotificationstopped = true;

                db.Physiciannotifications.Update(phyNoti);
                await db.SaveChangesAsync();

                TempData["Provider"] = "Notification Started Successfully";
                return RedirectToAction("Provider", new { id = id });
            }
            else
            {
                phyNoti.Isnotificationstopped = false;

                db.Physiciannotifications.Update(phyNoti);
                await db.SaveChangesAsync();

                TempData["Provider"] = "Notification Stopped Successfully";
                return RedirectToAction("Provider", new { id = id });
            }

        }

        [HttpPost]
        public async Task<IActionResult> ContactProvider(string msg, int id)
        {
            var phy = await db.Physicians.Where(x => x.Physicianid == id).SingleOrDefaultAsync();

            var emailLog = new Emaillog()
            {
                Emailtemplate = "Contact Provider",
                Subjectname = msg,
                Emailid = phy.Email,
                Confirmationnumber = phy.Mobile,
                Physicianid = id,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };
            db.Emaillogs.Add(emailLog);

            ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Contact Provider", "Send Mail to Provider");

            await db.SaveChangesAsync();

            TempData["MailSend"] = "Mail Send Successfully";
            return RedirectToAction("Provider");
        }

        public async Task<IActionResult> EditProvider(int id)
        {
            var phy = await db.Physicians.Where(x => x.Physicianid == id).FirstOrDefaultAsync();
            List<int> List = await db.Physicianregions.Where(x => x.Physicianid == phy.Physicianid).Select(x => x.Regionid).ToListAsync();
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

                TempData["EditProvider"] = "Provider Data Edited Successfully";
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

                if (data.CProvider.CheckBoxList != null)
                {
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
                }

                TempData["EditProvider"] = "Provider Data Edited Successfully";
                return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
            }

            else if (data.CProvider.providercount == 3)
            {
                var phyCount = await db.Physicians.CountAsync();
                var cp = new Physician();
                var Phy = await db.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

                cp.Firstname = Phy.Firstname;
                cp.Email = Phy.Email;
                cp.Businessname = Phy.Businessname;
                cp.Businesswebsite = Phy.Businesswebsite;
                cp.Address1 = data.CProvider.Address1;
                cp.Address2 = data.CProvider.Address2;
                cp.City = data.CProvider.City;
                cp.Zip = data.CProvider.Zipcode;
                cp.Createdby = data.CProvider.Aspnetuserid;
                cp.Createddate = DateTime.Now;
                cp.Regionid = data.CProvider.Regionid;

                db.Physicians.Update(cp);
                await db.SaveChangesAsync();


                TempData["EditProvider"] = "Provider Data Edited Successfully";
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

                TempData["EditProvider"] = "Provider Data Edited Successfully";
                return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
            }

            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletePhysician(int id)
        {
            var phy = from r in db.Physicians
                      select new Physician
                      {
                          Isdeleted = true,
                      };

            db.Physicians.UpdateRange(phy);
            await db.SaveChangesAsync();

            TempData["DeleteProvider"] = "Provider Deleted Successfully";
            return RedirectToAction("Provider");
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
        public async Task<IActionResult> CreateProvider(Providers data)
        {
            if (data.CProvider.UserName != null)
            {
                // Aspnetuser
                var aspCount = await db.Aspnetusers.CountAsync();
                var asp = new Aspnetuser();

                asp.Id = Convert.ToString(aspCount + 1);
                asp.Username = data.CProvider.UserName;
                asp.Passwordhash = data.CProvider.Password;
                asp.Createddate = DateTime.Now;
                asp.Email = data.CProvider.Email;

                db.Aspnetusers.Add(asp);
                await db.SaveChangesAsync();

                // Physician
                var phyCount = await db.Physicians.CountAsync();
                var cp = new Physician();

                cp.Physicianid = phyCount + 1;
                cp.Aspnetuserid = data.CProvider.Aspnetuserid;
                cp.Roleid = data.CProvider.Roleid;
                cp.Firstname = data.CProvider.Firstname;
                cp.Lastname = data.CProvider.Lastname;
                cp.Email = data.CProvider.Email;
                cp.Mobile = data.CProvider.Mobile;
                cp.Medicallicense = data.CProvider.MedicalLicense;
                cp.Npinumber = data.CProvider.NPInumber;
                cp.Address1 = data.CProvider.Address1;
                cp.Address2 = data.CProvider.Address2;
                cp.City = data.CProvider.City;
                cp.Zip = data.CProvider.Zipcode;
                cp.Createdby = data.CProvider.Aspnetuserid;
                cp.Createddate = DateTime.Now;
                cp.Regionid = data.CProvider.Regionid;
                cp.Businessname = data.CProvider.BusinessName;
                cp.Businesswebsite = data.CProvider.BusinessWebsite;
                cp.Adminnotes = data.CProvider.AdminNotes;

                db.Physicians.Add(cp);
                await db.SaveChangesAsync();

                // Physician Region
                List<int> List = data.CProvider.CheckBoxList.Split(", ").Select(int.Parse).ToList();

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

                TempData["CreateProvider"] = "Provider Created Successfully";
                return RedirectToAction("Provider");
            }
            else
            {
                TempData["CreateProviderFailed"] = "Failed to Create Provider";
                return RedirectToAction("CreateProvider", new { aspid = data.CProvider.Aspnetuserid });
            }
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
            var day = from sft in db.Shifts
                      join sftDtl in db.Shiftdetails
                      on sft.Shiftid equals sftDtl.Shiftid
                      select new Day()
                      {
                          date = sft.Startdate.Day,
                          hr = sftDtl.Starttime.Hour,
                      };

            var sch = new Scheduling()
            {
                Day = day,
                Physicians = await db.Physicians.ToListAsync()
            };

            return PartialView("/Views/AdminProvider/_Day.cshtml", sch);
        }

        public async Task<IActionResult> Week()
        {
            var sch = new Scheduling()
            {
                Physicians = await db.Physicians.ToListAsync()
            };

            return PartialView("/Views/AdminProvider/_Week.cshtml", sch);
        }

        public async Task<IActionResult> Month()
        {
            return PartialView("/Views/AdminProvider/_Month.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateShift(Scheduling sch)
        {
            var asp = await db.Aspnetusers.Where(x => x.Id == sch.CreateShift.CreatedBy).SingleOrDefaultAsync();
            var shift = new Shift()
            {
                Physicianid = sch.CreateShift.Physicianid,
                Startdate = sch.CreateShift.ShiftDate,
                Isrepeat = sch.CreateShift.IsRepeat,
                Repeatupto = sch.CreateShift.RepeatUpto,
                Weekdays = sch.CreateShift.Weekdays,
                Createddate = DateTime.Now,
                Createdby = asp.Username,
            };

            db.Shifts.Add(shift);
            await db.SaveChangesAsync();

            var shiftDetail = new Shiftdetail()
            {
                Shiftid = shift.Shiftid,
                Shiftdate = sch.CreateShift.ShiftDate,
                Regionid = sch.CreateShift.RegionId,
                Starttime = sch.CreateShift.StartTime,
                Endtime = sch.CreateShift.EndTime,
                Isdeleted = false,
                Status = 2,
            };

            db.Shiftdetails.Add(shiftDetail);
            await db.SaveChangesAsync();

            var shiftReg = new Shiftdetailregion()
            {
                Shiftdetailid = shiftDetail.Shiftdetailid,
                Regionid = sch.CreateShift.RegionId,
                Isdeleted = false
            };

            db.Shiftdetailregions.Add(shiftReg);
            await db.SaveChangesAsync();

            TempData["CreateShift"] = "Shift Created Successfully";
            return RedirectToAction("Scheduling");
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

                TempData["FileUpload"] = "File Upload Successfully";
                return Ok();
            }

            TempData["FileUploadFailed"] = "File Uploading Failed";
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

                TempData["FileUpload"] = "File Upload Successfully";
                return Ok();
            }

            TempData["FileUploadFailed"] = "File Uploading Failed";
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

    }
}
