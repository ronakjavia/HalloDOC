using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessAccessLayer.Respository
{
    public class ProviderActionsRepo : IProviderActionsRepo
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public ProviderActionsRepo(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfiguration)
        {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfiguration;
        }

        public async Task<ViewCase> ViewCaseP(int id)
        {
            var Req = _halloDocDbContext.Requests.Where(x => x.Requestid == id).FirstOrDefault();

            var ReqClient = _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).SingleOrDefault();
            var viewCase = new ViewCase();

            viewCase.Physicians = _halloDocDbContext.Physicians.ToList();
            viewCase.Regions = _halloDocDbContext.Regions.ToList();
            viewCase.CaseTags = _halloDocDbContext.Casetags.ToList();
            viewCase.Requestid = id;
            viewCase.Requestclientid = ReqClient.Requestclientid;
            viewCase.Notes = ReqClient.Notes;
            viewCase.Firstname = ReqClient.Firstname;
            viewCase.Lastname = ReqClient.Lastname;
            viewCase.Email = ReqClient.Email;
            viewCase.BirthDate = new DateTime((int)ReqClient.Intyear, Convert.ToInt32(ReqClient.Strmonth), (int)ReqClient.Intdate);
            viewCase.Phonenumber = ReqClient.Phonenumber;
            viewCase.Address = ReqClient.Street + ReqClient.City + " - " + ReqClient.Zipcode;
            viewCase.Region = ReqClient.State;

            return viewCase;
        }

        public async Task<int> ViewCaseP(int id, ViewCase viewuser)
        {
            var ReqClient = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            if (ReqClient != null)
            {
                ReqClient.Phonenumber = viewuser.Phonenumber;
                ReqClient.Email = viewuser.Email;

                _halloDocDbContext.Requestclients.Update(ReqClient);
                await _halloDocDbContext.SaveChangesAsync();
            }

            return id;
        }

        public async Task<ViewNotes> ViewNotesP(int id)
        {
            var viewNotes = await _halloDocDbContext.Requestnotes.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var notes = new ViewNotes();
            var statuslog = await _halloDocDbContext.Requeststatuslogs.Where(x => x.Requestid == id).FirstOrDefaultAsync();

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

        public async Task<bool> ViewNotesP(int id, ViewNotes data, int userid)
        {
            var reqNote = _halloDocDbContext.Requestnotes.Max(x => x.Requestid);
            var user = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(userid)).SingleOrDefaultAsync();
            var ReqNotesId = await _halloDocDbContext.Requestnotes.Where(x => x.Requestid == id).FirstOrDefaultAsync();

            if (ReqNotesId == null)
            {
                int count = await _halloDocDbContext.Requestnotes.CountAsync();
                var x = new Requestnote()
                {
                    Requestnotesid = reqNote + 1,
                    Requestid = id,
                    Createdby = user.Username,
                    Createddate = DateTime.Now,
                    Physiciannotes = data.Physiciannotes,
                };

                _halloDocDbContext.Requestnotes.Add(x);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                ReqNotesId.Physiciannotes = data.Physiciannotes;

                _halloDocDbContext.Requestnotes.Update(ReqNotesId);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
        }

        public async Task<ViewUpload> ViewUploadsP(int id)
        {
            Requestclient reqCli = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            List<Requestwisefile> reqFile = await _halloDocDbContext.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

            ViewUpload data = new ViewUpload()
            {
                Firstname = reqCli.Firstname + " " + reqCli.Lastname,
                Requestid = id,
                requestwisefiles = reqFile,
                TotalFile = reqFile.Count,
            };

            return data;
        }

        public async Task<bool> sendMailP(int id, string[] FileName)
        {
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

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

            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendDocMailP("tatva.dotnet.ronakjavia@outlook.com", "SendMail", "Mail for Document(s)", FileName);

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteFileP(int id, string fileName)
        {
            var filePath = "wwwroot/Files/PhyFiles/" + fileName;

            if (id != null)
            {
                var result = await _halloDocDbContext.Requestwisefiles.Where(x => x.Requestid == id && x.Filename == fileName && x.Isdeleted != true).FirstOrDefaultAsync();

                if (result != null)
                {
                    result.Isdeleted = true;
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<Orders> OrdersP()
        {
            var orders = new Orders();

            orders.HealthProfessionType = _halloDocDbContext.Healthprofessionaltypes.ToList();
            orders.HealthProfession = _halloDocDbContext.Healthprofessionals.ToList();

            return orders;
        }

        public async Task<Orders> OrderssP(string ProfessionType)
        {
            var orders = new Orders();
            if (ProfessionType != null)
            {

                var ProfessionTypeId = await _halloDocDbContext.Healthprofessionaltypes.Where(x => x.Professionname == ProfessionType).FirstOrDefaultAsync();
                var vendors = await _halloDocDbContext.Healthprofessionals.Where(x => x.Profession == ProfessionTypeId.Healthprofessionalid).Select(x => x.Vendorname).ToListAsync();

                orders.Vendors = vendors;
            }

            return orders;
        }

        public async Task<Orders> OrdersssP(string vendorName)
        {
            var order = new Orders();

            if (vendorName != null)
            {
                var data = await _halloDocDbContext.Healthprofessionals.Where(x => x.Vendorname == vendorName).FirstOrDefaultAsync();

                order.Faxnumber = data.Faxnumber;
                order.Email = data.Email;
                order.Businesscontact = data.Businesscontact;
            }

            return order;
        }

        public async Task<bool> OrdersP(int id, Orders data)
        {
            var x = await _halloDocDbContext.Healthprofessionals.Where(x => x.Vendorname == data.VendorName).FirstOrDefaultAsync();
            var y = new Orderdetail();

            y.Requestid = id;
            y.Vendorid = x.Vendorid;
            y.Email = data.Email;
            y.Businesscontact = data.Businesscontact;
            y.Faxnumber = data.Faxnumber;
            y.Createddate = DateTime.Now;
            y.Prescription = data.Prescription;
            y.Noofrefill = data.Noofrefill;

            _halloDocDbContext.Orderdetails.Add(y);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SendAgreementCaseP(int id)
        {
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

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

                _halloDocDbContext.Emaillogs.Add(emailLog);

                _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "SendMail", "Mail for AgreementCase");

                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<EncounterCase> EncounterCaseP(int id)
        {
            var data = new EncounterCase();
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var reqclient = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var EnCase = await _halloDocDbContext.Encounterformdetails.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            data.Requestid = req.Requestid;
            data.FirstName = req.Firstname;
            data.LastName = req.Lastname;
            data.Email = req.Email;
            data.PhoneNumber = req.Phonenumber;
            data.Date = DateTime.Now.Date;
            data.DOB = new DateTime((int)reqclient.Intyear, Convert.ToInt32(reqclient.Strmonth.Trim()), (int)reqclient.Intdate);
            data.Location = reqclient.Street + ", " + reqclient.City + ", " + reqclient.State + " - " + reqclient.Zipcode;

            if (EnCase != null && EnCase.Isfinalize == false)
            {
                data.PhysicianID = EnCase.Physicianid;
                data.RequestClientid = EnCase.Requestclientid;
                data.ABD = EnCase.Abd;
                data.Allergies = EnCase.Allergies;
                data.BloodPressureD = EnCase.BpD;
                data.BloodPressureS = EnCase.BpS;
                data.Chest = EnCase.Chest;
                data.CV = EnCase.Cv;
                data.Diagnosis = EnCase.Diagnosis;
                data.Extr = EnCase.Extr;
                data.Heent = EnCase.Heent;
                data.Hr = EnCase.Hr;
                data.MedicationsDispensed = EnCase.Medicationdispensed;
                data.Medications = EnCase.Medications;
                data.Neuro = EnCase.Neuro;
                data.Other = EnCase.Other;
                data.O2 = EnCase.O2;
                data.Pain = EnCase.Pain;
                data.Procedures = EnCase.Procedure;
                data.Skin = EnCase.Skin;
                data.Temp = EnCase.Temp;
                data.Treatment = EnCase.Treatmentplan;
                data.HistoryOfP = EnCase.Injuryhistory;
                data.HistoryOfMedical = EnCase.Medicalhistory;
            }

            return data;
        }

        public async Task<bool> EncounterCaseP(int id, EncounterCase data)
        {
            var phy = await _halloDocDbContext.Physicians.Where(x => x.Firstname == data.Userid).FirstOrDefaultAsync();
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var reqclient = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            var encounter = new Encounterformdetail();


            encounter.Requestid = id;
            encounter.Physicianid = phy.Physicianid;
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
            encounter.Createdby = phy.Physicianid;
            encounter.Isfinalize = false;

            if (data.HouseConsult == 1)
            {
                req.Status = 4;

                _halloDocDbContext.Requests.Update(req);
                await _halloDocDbContext.SaveChangesAsync();
            }


            _halloDocDbContext.Encounterformdetails.Add(encounter);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsFinalize(int id)
        {
            var encounter = await _halloDocDbContext.Encounterformdetails.Where(x => x.Requestid == id && x.Isfinalize == false).SingleOrDefaultAsync();

            if (encounter != null)
            {
                encounter.Isfinalize = true;

                _halloDocDbContext.Encounterformdetails.Update(encounter);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> ProviderUploadP(IFormFile Filename, int Requestid)
        {
            if (Filename != null && Filename.Length > 0)
            {
                var file = await _halloDocDbContext.Requestwisefiles.Where(x => x.Requestid == Requestid
                            && x.Filename == Filename.FileName).SingleOrDefaultAsync();

                var fileName = Path.GetFileNameWithoutExtension(Filename.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "PhyFiles", fileName);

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

                    _halloDocDbContext.Requestwisefiles.Add(ReqFile);
                    await _halloDocDbContext.SaveChangesAsync();
                }
                else if (file.Isdeleted == true)
                {
                    var ReqFile = new Requestwisefile()
                    {
                        Createddate = DateTime.Now,
                        Isdeleted = false,
                    };

                    _halloDocDbContext.Requestwisefiles.Update(ReqFile);
                    await _halloDocDbContext.SaveChangesAsync();
                }
                else if (file.Isdeleted != true)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> TransferCaseP(int Id, string text, int Userid)
        {
            if (Id != null)
            {
                var user = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(Userid)).SingleOrDefaultAsync();
                var Req = await _halloDocDbContext.Requests.Where(x => x.Requestid == Id).FirstOrDefaultAsync();

                Req.Status = 1;
                Req.Userid = Userid;

                _halloDocDbContext.Requests.Update(Req);
                await _halloDocDbContext.SaveChangesAsync();

                int count = await _halloDocDbContext.Requestnotes.CountAsync();
                var x = new Requestnote()
                {
                    Requestnotesid = count + 1,
                    Requestid = Id,
                    Createdby = user.Username,
                    Createddate = DateTime.Now,
                    Adminnotes = text,
                };

                _halloDocDbContext.Requestnotes.Add(x);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<ViewUpload> ConcludeCareP(int id)
        {
            Requestclient reqCli = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            List<Requestwisefile> reqFile = await _halloDocDbContext.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

            ViewUpload data = new ViewUpload()
            {
                Firstname = reqCli.Firstname + " " + reqCli.Lastname,
                Requestid = reqCli.Requestid,
                requestwisefiles = reqFile,
                TotalFile = reqFile.Count,
            };

            return data;
        }

        public async Task<bool> AcceptP(int id, int Userid)
        {
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            if (req != null)
            {
                req.Accepteddate = DateTime.Now;

                _halloDocDbContext.Requests.Update(req);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
