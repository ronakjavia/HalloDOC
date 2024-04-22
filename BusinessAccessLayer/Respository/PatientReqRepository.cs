using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class PatientReqRepository : IPatientReqRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public PatientReqRepository(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfiguration)
        {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfiguration;
        }

        public async Task<bool> CheckEmail(string? email)
        {
            var emailfind = await _halloDocDbContext.Aspnetusers.Where(x => x.Email == email).SingleOrDefaultAsync();
            bool token = emailfind != null;

            return token;
        }

        public async Task<PatientReq> CreatePatientReq()
        {
            PatientReq patientReq = new PatientReq()
            {
                Regions = await _halloDocDbContext.Regions.ToListAsync(),
            };

            return patientReq;
        }

        public async Task<bool> CreatePatientReq(PatientReq viewuser)
        {
            var Req = new Request();
            var ReqCount = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);
            var userCount = await _halloDocDbContext.Users.MaxAsync(x => x.Userid);
            var regionId = await _halloDocDbContext.Regions.Where(x => x.Name == viewuser.State).SingleOrDefaultAsync();

            Req.Requestid = ReqCount + 1;
            Req.Requesttypeid = 1;
            Req.Firstname = viewuser.Firstname;
            Req.Lastname = viewuser.Lastname;
            Req.Email = viewuser.Email;
            Req.Phonenumber = viewuser.Phonenumber;
            Req.Isurgentemailsent = true;
            Req.Createddate = DateTime.Now;
            Req.Status = 1;

            _halloDocDbContext.Requests.Add(Req);
            await _halloDocDbContext.SaveChangesAsync();

            if (viewuser.PassWord != null)
            {
                var aspNetUser = new Aspnetuser()
                {
                    Id = Convert.ToString(Guid.NewGuid()),
                    Username = viewuser.Email,
                    Passwordhash = viewuser.PassWord,
                    Email = viewuser.Email,
                    Createddate = DateTime.Now,
                };

                _halloDocDbContext.Aspnetusers.Add(aspNetUser);
                await _halloDocDbContext.SaveChangesAsync();

                var user = new User()
                {
                    Userid = userCount + 1,
                    Aspnetuserid = aspNetUser.Id,
                    Firstname = viewuser.Firstname,
                    Lastname = viewuser.Lastname,
                    Email = viewuser.Email,
                    Createdby = aspNetUser.Id,
                    Createddate = DateTime.Now,
                    Intdate = viewuser.BirthDate.Day,
                    Strmonth = viewuser.BirthDate.Month.ToString(),
                    Intyear = viewuser.BirthDate.Year,
                };

                _halloDocDbContext.Users.Add(user);
                await _halloDocDbContext.SaveChangesAsync();

            }
            else
            {
                Req.Userid = viewuser.Userid;
            }

            var ReqClient = new Requestclient()
            {
                Requestid = ReqCount + 1,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Intdate = viewuser.BirthDate.Day,
                Strmonth = viewuser.BirthDate.Month.ToString(),
                Intyear = viewuser.BirthDate.Year,
                Regionid = regionId.Regionid,
            };

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            viewuser.UploadFile = UploadFile(viewuser.Filename, ReqClient.Requestid);

            var data2 = new Requestwisefile()
            {
                Requestid = ReqCount + 1,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Requestwisefiles.Add(data2);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<FamilyFriendReq> FriendReq()
        {
            FamilyFriendReq familyFriendReq = new FamilyFriendReq()
            {
                Regions = await _halloDocDbContext.Regions.ToListAsync(),
            };

            return familyFriendReq;
        }

        public async Task<bool> FriendReq(FamilyFriendReq viewuser)
        {
            var ReqCount = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);
            var regionId = await _halloDocDbContext.Regions.Where(x => x.Name == viewuser.State).SingleOrDefaultAsync();

            // Family/Friend Data
            var Req = new Request()
            {
                Requestid = ReqCount + 1,
                Requesttypeid = 2,
                Status = 1,
                Firstname = viewuser.Firstname,
                Lastname = viewuser.Lastname,
                Email = viewuser.Email,
                Phonenumber = viewuser.Phonenumber,
                Createddate = DateTime.Now,

                Isurgentemailsent = true,
            };

            _halloDocDbContext.Requests.Add(Req);
            await _halloDocDbContext.SaveChangesAsync();

            // Patient Data
            var data2 = new Requestclient()
            {
                Requestid = ReqCount + 1,
                Notes = viewuser.Notes,
                Firstname = viewuser.FF_FirstName,
                Lastname = viewuser.FF_LastName,
                Email = viewuser.FF_Email,
                Phonenumber = viewuser.FF_PhoneNumber,
                Street = viewuser.Street,
                City = viewuser.City,
                State = viewuser.State,
                Zipcode = viewuser.Zipcode,
                Intdate = viewuser.BirthDate.Day,
                Strmonth = viewuser.BirthDate.Month.ToString(),
                Intyear = viewuser.BirthDate.Year,
                Regionid = regionId.Regionid,
            };

            _halloDocDbContext.Requestclients.Add(data2);
            await _halloDocDbContext.SaveChangesAsync();


            viewuser.UploadFile = UploadFile(viewuser.Filename, Req.Requestid);

            var data3 = new Requestwisefile()
            {
                Requestid = ReqCount + 1,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Requestwisefiles.Add(data3);
            await _halloDocDbContext.SaveChangesAsync();

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.Phonenumber,
                Requestid = ReqCount + 1,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };
            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ConciergeReq> ConciergeReq()
        {
            ConciergeReq conciergeReq = new ConciergeReq()
            {
                Regions = await _halloDocDbContext.Regions.ToListAsync(),
            };

            return conciergeReq;
        }

        public async Task<bool> ConciergeReq(ConciergeReq viewuser)
        {
            var ReqCount = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);

            // Concierge Data
            var Con = new Concierge()
            {
                Conciergename = viewuser.CON_FirstName + viewuser.CON_LastName,
                Street = viewuser.CON_Street,
                City = viewuser.CON_City,
                State = viewuser.CON_State,
                Zipcode = viewuser.CON_ZipCode,
                Createddate = DateTime.Now
            };

            _halloDocDbContext.Concierges.Add(Con);
            await _halloDocDbContext.SaveChangesAsync();

            // Concierge Data
            var Req = new Request()
            {
                Requestid = ReqCount + 1,
                Requesttypeid = 3,
                Status = 1,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Createddate = DateTime.Now,
                Isurgentemailsent = true,
            };

            _halloDocDbContext.Requests.Add(Req);
            await _halloDocDbContext.SaveChangesAsync();

            // Patient Data
            var ReqClient = new Requestclient()
            {
                Requestid = ReqCount + 1,
                Notes = viewuser.Symptoms,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Intdate = viewuser.BirthDate.Day,
                Strmonth = Convert.ToString(viewuser.BirthDate.Month),
                Intyear = viewuser.BirthDate.Year,
            };

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            var ReqConcierge = new Requestconcierge()
            {
                Requestid = ReqCount + 1,
                Conciergeid = Con.Conciergeid,
            };

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.PhoneNumber,
                Requestid = ReqCount + 1,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };

            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<BusinessReq> BusinessReq()
        {
            BusinessReq businessReq = new BusinessReq()
            {
                Regions = await _halloDocDbContext.Regions.ToListAsync(),
            };

            return businessReq;
        }

        public async Task<bool> BusinessReq(BusinessReq viewuser)
        {
            var ReqCount = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);

            // Business Data
            var Busi = new Business()
            {
                Name = viewuser.BUP_FirstName + viewuser.BUP_LastName,
                Phonenumber = viewuser.BUP_PhoneNumber,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Businesses.Add(Busi);
            await _halloDocDbContext.SaveChangesAsync();


            // Business Data
            var Req = new Request()
            {
                Requestid = ReqCount + 1,
                Requesttypeid = 4,
                Status = 1,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Isurgentemailsent = false,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Requests.Add(Req);
            await _halloDocDbContext.SaveChangesAsync();

            // Patient Data
            var ReqClient = new Requestclient()
            {
                Requestid = ReqCount + 1,
                Notes = viewuser.Symptoms,
                Firstname = viewuser.FirstName,
                Lastname = viewuser.LastName,
                Email = viewuser.Email,
                Phonenumber = viewuser.PhoneNumber,
                Street = viewuser.Street,
                City = viewuser.City,
                Zipcode = viewuser.ZipCode,
                State = viewuser.State,
                Intdate = viewuser.BirthDate.Day,
                Strmonth = viewuser.BirthDate.Month.ToString(),
                Intyear = viewuser.BirthDate.Year,
            };

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.PhoneNumber,
                Requestid = ReqCount + 1,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };

            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public string UploadFile(IFormFile UploadFile, int Requestid)
        {
            string filePath = null;
            if (UploadFile != null && UploadFile.Length > 0)
            {
                var fileName = Path.GetFileNameWithoutExtension(UploadFile.FileName);
                filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "UploadFiles", fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    UploadFile.CopyTo(fileStream);
                }
            }
            return filePath;
        }
    }
}
