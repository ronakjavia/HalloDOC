using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class ActionsRepo : IActionsRepo
    {
        private readonly HalloDocDbContext db;
        private readonly EmailConfiguration ec;

        public ActionsRepo(HalloDocDbContext db, EmailConfiguration ec)
        {
            this.db = db;
            this.ec = ec;
        }

        public async Task<ViewCase> ViewCase(int id)
        {
            var Req = db.Requests.Where(x => x.Requestid == id).FirstOrDefault();

            var ReqClient = db.Requestclients.Where(x => x.Requestid == id).SingleOrDefault();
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
            viewCase.BirthDate = new DateTime((int)ReqClient.Intyear, Convert.ToInt32(ReqClient.Strmonth), (int)ReqClient.Intdate);

            return viewCase;
        }

        public async Task<int> ViewCase(int id, ViewCase viewuser)
        {
            var ReqClient = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            if (ReqClient != null)
            {
                ReqClient.Phonenumber = viewuser.Phonenumber;
                ReqClient.Email = viewuser.Email;

                db.Requestclients.Update(ReqClient);
                await db.SaveChangesAsync();
            }

            return id;
        }

        public async Task<ViewNotes> ViewNotes(int id)
        {
            var viewNotes = await db.Requestnotes.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var notes = new ViewNotes();
            var statuslog = await db.Requeststatuslogs.Where(x => x.Requestid == id).FirstOrDefaultAsync();

            if (viewNotes != null && statuslog != null)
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
            else if (viewNotes != null && statuslog == null)
            {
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

            return notes;
        }

        public async Task<bool> ViewNotes(int id, ViewNotes data, int userid)
        {
            var reqNote = db.Requestnotes.Max(x => x.Requestnotesid);
            var user = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(userid)).SingleOrDefaultAsync();
            var ReqClient = await db.Requestnotes.Where(x => x.Requestid == id).FirstOrDefaultAsync();

            if (ReqClient != null)
            {
                int count = await db.Requestnotes.CountAsync();
                var x = new Requestnote()
                {
                    Requestnotesid = reqNote + 1,
                    Requestid = id,
                    Createdby = user.Username,
                    Createddate = DateTime.Now,
                    Adminnotes = data.Adminnotes,
                };

                db.Requestnotes.Add(x);
                await db.SaveChangesAsync();

                return true;
            }
            else
            {
                ReqClient.Adminnotes = data.Adminnotes;

                db.Requestnotes.Update(ReqClient);
                await db.SaveChangesAsync();

                return true;
            }
        }

        public async Task<bool> AssignCase(int id, string text, string region, int phy)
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

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> CancelCase(int id, string text, string select)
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

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> BlockCase(int id, string text)
        {
            var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var caseTag = new Casetag();

            if (ReqID != null)
            {
                ReqID.Status = 7;

                db.Requests.Update(ReqID);
                await db.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<ViewUpload> ViewUploads(int id)
        {
            Requestclient reqCli = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            List<Requestwisefile> reqFile = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

            ViewUpload data = new ViewUpload()
            {
                Firstname = reqCli.Firstname + " " + reqCli.Lastname,
                Requestid = reqCli.Requestid,
                requestwisefiles = reqFile,
                TotalFile = reqFile.Count,
            };

            return data;
        }

        public async Task<bool> sendMail(int id, string[] FileName)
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

            return true;
        }

        public async Task<bool> DeleteFile(int id, string fileName)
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

                return true;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<Orders> Orders()
        {
            var orders = new Orders();

            orders.HealthProfessionType = db.Healthprofessionaltypes.ToList();
            orders.HealthProfession = db.Healthprofessionals.ToList();

            return orders;
        }

        public async Task<Orders> Orderss(string ProfessionType)
        {
            var orders = new Orders();
            if (ProfessionType != null)
            {

                var ProfessionTypeId = await db.Healthprofessionaltypes.Where(x => x.Professionname == ProfessionType).FirstOrDefaultAsync();
                var vendors = await db.Healthprofessionals.Where(x => x.Profession == ProfessionTypeId.Healthprofessionalid).Select(x => x.Vendorname).ToListAsync();

                orders.Vendors = vendors;
            }

            return orders;
        }

        public async Task<Orders> Ordersss(string vendorName)
        {
            var order = new Orders();

            if (vendorName != null)
            {
                var data = await db.Healthprofessionals.Where(x => x.Vendorname == vendorName).FirstOrDefaultAsync();

                order.Faxnumber = data.Faxnumber;
                order.Email = data.Email;
                order.Businesscontact = data.Businesscontact;
            }

            return order;
        }

        public async Task<bool> Orders(int id, Orders data)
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

            return true;
        }

        public async Task<bool> TransferCase(int id, string text, string select1, string select2)
        {
            var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var ReqClientId = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            var statusLog = new Requeststatuslog();

            if (ReqID != null)
            {
                ReqID.Physicianid = Convert.ToInt16(select2);
                db.Requests.Update(ReqID);
                await db.SaveChangesAsync();

                statusLog.Requestid = id;
                statusLog.Status = 2;
                statusLog.Createddate = DateTime.Now;
                statusLog.Notes = "Admin transferred to " + select2 + " on " + DateTime.Now.Date + "at" + DateTime.Now.TimeOfDay;

                db.Requeststatuslogs.Add(statusLog);
                await db.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> ClearCase(int id)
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

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> SendAgreementCase(int id)
        {
            var req = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            if (req != null)
            {
                var emailLog = new Emaillog()
                {
                    Emailtemplate = "Agreement Mail",
                    Subjectname = "Hiii, " + req.Firstname + " " + req.Lastname,
                    Emailid = req.Email,
                    Confirmationnumber = req.Phonenumber,
                    Requestid = req.Requestid,
                    Createdate = DateTime.Now,
                    Sentdate = DateTime.Now,
                    Isemailsent = true,
                };

                db.Emaillogs.Add(emailLog);

                ec.SendMail("tatva.dotnet.ronakjavia@outlook.com", "SendMail", "Mail for AgreementCase");

                await db.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<EncounterCase> EncounterCase(int id)
        {
            var data = new EncounterCase();
            var req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var reqclient = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();

            data.FirstName = req.Firstname;
            data.LastName = req.Lastname;
            data.Email = req.Email;
            data.PhoneNumber = req.Phonenumber;
            data.Date = DateTime.Now.Date;
            data.Location = reqclient.Street + ", " + reqclient.City + ", " + reqclient.State + " - " + reqclient.Zipcode;
            data.DOB = new DateTime((int)reqclient.Intyear, Convert.ToInt32(reqclient.Strmonth.Trim()), (int)reqclient.Intdate);

            return data;
        }

        public async Task<bool> EncounterCase(int id, EncounterCase data)
        {
            var admin = await db.Admins.Where(x => x.Aspnetuserid == data.Userid).SingleOrDefaultAsync();
            var req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var reqclient = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var encounter = new Encounterformdetail();

            encounter.Requestid = id;
            encounter.Adminid = admin.Adminid;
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
            encounter.Createddate = DateTime.Now;
            encounter.Createdby = (short)admin.Adminid;

            db.Encounterformdetails.Add(encounter);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<CloseCase> CloseCase(int id)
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
                data.TotalFile = reqFile.Count();
            }
            return data;
        }

        public async Task<bool> CloseCase(int id, CloseCase data)
        {
            var reqcli = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            reqcli.Phonenumber = data.PhoneNumber;
            reqcli.Email = data.Email;

            db.Requestclients.Update(reqcli);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CloseTheCase(int id)
        {
            var ReqID = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            if (ReqID != null)
            {
                ReqID.Status = 6;

                db.Requests.Update(ReqID);
                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> AdminUpload(IFormFile Filename, int Requestid)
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
                        Filename = fileName,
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
                    return true;
                }
            }
            return false;
        }

    }
}
