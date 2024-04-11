using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace HalloDoc.Controllers.Admin
{
    public class AdminActionsController : Controller
    {
        private readonly HalloDocDbContext db;
        private readonly EmailConfiguration ec;

        public AdminActionsController(HalloDocDbContext db, EmailConfiguration ec)
        {
            this.db = db;
            this.ec = ec;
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

            TempData["ViewCase"] = "View Case Updated Successfully";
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

                TempData["ViewNotes"] = "View Notes Added Successfully";
                return RedirectToAction("ViewNotes", new { id = id });
            }
            else
            {
                ReqClient.Adminnotes = data.Adminnotes;

                db.Requestnotes.Update(ReqClient);
                await db.SaveChangesAsync();

                TempData["AdminNotes"] = "Admin Notes Updated Successfully";
                return RedirectToAction("ViewNotes", "Admin");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignCase(int id, string text, string region, int phy)
        {
            var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var ReqClientId = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var PhyName = await db.Physicians.Where(x => x.Physicianid == phy).Select(x => x.Firstname).SingleOrDefaultAsync();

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
                statusLog.Notes = "Admin assign to " + PhyName + " on " + statusLog.Createddate.Date + "at" + statusLog.Createddate.TimeOfDay;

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

                TempData["AssignCase"] = "Case Assign Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["AssignCaseFailed"] = "Case Assigning Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelCase(int id, string text, string select)
        {
            var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var Phy = await db.Physicians.Where(x => x.Physicianid == ReqID.Physicianid).Select(x => x.Firstname).SingleOrDefaultAsync();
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
                statusLog.Notes = "Admin transferred to" + Phy + " on " + statusLog.Createddate.Date + "at" + statusLog.Createddate.TimeOfDay;

                db.Requeststatuslogs.Add(statusLog);
                await db.SaveChangesAsync();

                TempData["CancelCase"] = "Case Cancelled Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["CancelCaseFailed"] = "Cancel Case Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BlockCase(int id)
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

                TempData["BlockCase"] = "Blocked Case Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["BlockCaseFailed"] = "Block Case Failed";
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

        [HttpPost]
        public async Task<IActionResult> sendMail(int id, string[] FileName)
        {
            var req = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            var emailLog = new Emaillog()
            {
                Emailtemplate = "Document(s) Mail",
                Subjectname = "Hiii, " + req.Firstname + " " + req.Lastname,
                Emailid = req.Email,
                Confirmationnumber = req.Phonenumber,
                Requestid = req.Requestid,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };

            db.Emaillogs.Add(emailLog);

            ec.SendDocMail("tatva.dotnet.ronakjavia@outlook.com", "SendMail", "Mail for Document(s)", FileName);

            await db.SaveChangesAsync();

            TempData["MailSend"] = "Send Mail Successfully";
            return RedirectToAction("ViewUploads", new { id = id });
        }

        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var filePath = "wwwroot/Files/UploadFiles/" + fileName;

            try
            {
                var result = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Filename == fileName && x.Isdeleted != true).FirstOrDefaultAsync();

                if (result != null)
                {
                    result.Isdeleted = true;
                    await db.SaveChangesAsync();
                }

                TempData["DeleteFile"] = "File Deleted Successfully";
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

            TempData["Order"] = "Order Data Added Successfully";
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
                statusLog.Notes = "Admin transferred to " + select2 + " on " + statusLog.Createddate.Date + "at" + statusLog.Createddate.TimeOfDay;

                db.Requeststatuslogs.Add(statusLog);
                await db.SaveChangesAsync();

                TempData["Transfer"] = "Transfer Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["TransferFailed"] = "Transfer Case Data Adding Failed";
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
                statusLog.Notes = "Admin clear case on " + statusLog.Createddate + "at" + statusLog.Createddate.TimeOfDay;

                db.Requeststatuslogs.Add(statusLog);
                await db.SaveChangesAsync();

                TempData["ClearCase"] = "Clear Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["ClearCaseFailed"] = "Clear Case Data Adding Failed";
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

            TempData["Encounter"] = "Encounter Case Data Added Successfully";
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

            TempData["CloseCase"] = "Close Case Updated Successfully";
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

            TempData["CloseTheCase"] = "Case Closed Successfully";
            return RedirectToAction("CloseCase", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminUpload(IFormFile Filename, int Requestid)
        {
            if (Filename != null && Filename.Length > 0)
            {
                var file = await db.Requestwisefiles.Where(x => x.Requestid == Requestid
                            && x.Filename == Filename.FileName).SingleOrDefaultAsync();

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
                        Isdeleted = false,
                    };

                    db.Requestwisefiles.Add(ReqFile);
                    await db.SaveChangesAsync();
                }
                else if (file.Isdeleted == true)
                {
                    var ReqFile = new Requestwisefile()
                    {
                        Createddate = DateTime.Now,
                        Isdeleted = false,
                    };

                    db.Requestwisefiles.Update(ReqFile);
                    await db.SaveChangesAsync();
                }
                else if (file.Isdeleted != true)
                {
                    return BadRequest("Already Existed");
                }
            }
            
            TempData["FileUpload"] = "File Upload Successfully";
            return RedirectToAction("ViewUploads", new { id = Requestid });

        }

        public IActionResult DownloadFile(string filename)
        {
            var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
            return PhysicalFile(path, "application/jpg", filename);
        }

    }
}
