using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Mvc;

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

        public async Task<bool> CheckEmailAsync(string? email)
        {
            var emailfind = await _halloDocDbContext.Aspnetusers.Where(x => x.Email == email).SingleOrDefaultAsync();
            bool token = emailfind != null;

            return token;
        }

        public async Task<bool> CreatePatientReq(PatientReq viewuser)
        {
            var Req = new Request();
            var userCount = await _halloDocDbContext.Users.CountAsync();

            Req.Requesttypeid = 1;
            Req.Firstname = viewuser.Firstname;
            Req.Lastname = viewuser.Lastname;
            Req.Email = viewuser.Email;
            Req.Phonenumber = viewuser.Phonenumber;
            Req.Isurgentemailsent = true;
            Req.Createddate = DateTime.Now;
            Req.Status = 3;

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
                Requestid = Req.Requestid,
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
            };

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            viewuser.UploadFile = UploadFile(viewuser.Filename, ReqClient.Requestid);

            var data2 = new Requestwisefile()
            {
                Requestid = Req.Requestid,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Requestwisefiles.Add(data2);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> FriendReq(FamilyFriendReq viewuser)
        {

            // Family/Friend Data
            var Req = new Request()
            {
                Requesttypeid = 2,
                Status = 2,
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
                Requestid = Req.Requestid,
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
            };

            _halloDocDbContext.Requestclients.Add(data2);
            await _halloDocDbContext.SaveChangesAsync();


            viewuser.UploadFile = UploadFile(viewuser.Filename, Req.Requestid);

            var data3 = new Requestwisefile()
            {
                Requestid = Req.Requestid,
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
                Requestid = Req.Requestid,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };
            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ConciergeReq(ConciergeReq viewuser)
        {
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
                Requesttypeid = 3,
                Status = 3,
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
                Requestid = Req.Requestid,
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
                Requestid = Req.Requestid,
                Conciergeid = Con.Conciergeid,
            };

            var emailLog = new Emaillog()
            {
                Emailtemplate = "HalloDOC Request",
                Subjectname = "Your HalloDOC Request have been Created",
                Emailid = viewuser.Email,
                Confirmationnumber = viewuser.PhoneNumber,
                Requestid = Req.Requestid,
                Createdate = DateTime.Now,
                Sentdate = DateTime.Now,
                Isemailsent = true,
            };

            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Your HalloDOC Request have been Created", "You have Successfully Created your HalloDOC Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> BusinessReq(BusinessReq viewuser)
        {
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
                Requesttypeid = 4,
                Status = 2,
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
                Requestid = Req.Requestid,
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
                Requestid = Req.Requestid,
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
                var fileName = Path.GetFileName(UploadFile.FileName);
                filePath = Path.Combine(fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    UploadFile.CopyTo(fileStream);
                }
            }
            return filePath;
        }
    }
}
