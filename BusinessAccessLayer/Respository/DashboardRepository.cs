using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;

namespace BusinessAccessLayer.Respository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;

        public DashboardRepository(HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
        }

        public List<Dashboard> Dashboard(int Id)
        {
            List<Dashboard> result = _halloDocDbContext.Requests
                             .Where(r => r.Userid == Convert.ToInt32(Id))
                             .OrderByDescending(x => x.Createddate)
                             .Select(r => new Dashboard
                             {
                                 Requestid = r.Requestid,
                                 Createddate = Convert.ToString(r.Createddate),
                                 Status = r.Status,
                                 FileCount = r.Requestwisefiles.Count(f => f.Requestid == r.Requestid && f.Isdeleted != true),
                             })
                             .ToList();

            return result;
        }

        public List<Dashboard> Document(int id)
        {
            var result = (from req in _halloDocDbContext.Requests
                          join reqFile in _halloDocDbContext.Requestwisefiles
                          on req.Requestid equals reqFile.Requestid
                          where reqFile.Requestid == id
                          orderby reqFile.Createddate
                          select new Dashboard
                          {
                              Requestid = reqFile.Requestid,
                              Firstname = req.Firstname,
                              Createddate = Convert.ToString(reqFile.Createddate),
                              Filename = reqFile.Filename,
                          }).ToList();

            return result;
        }

        public async Task<PatientReq> Me(int id)
        {
            var Me = await _halloDocDbContext.Users
                        .Where(r => r.Userid == Convert.ToInt32(id))
                        .Select(r => new PatientReq
                        {
                            Firstname = r.Firstname,
                            Lastname = r.Lastname,
                            Email = r.Email,
                            Phonenumber = r.Mobile,
                            BirthDate = new DateTime((int)r.Intyear, Convert.ToInt32(r.Strmonth.Trim()), (int)r.Intdate),
                        })
                        .FirstOrDefaultAsync();

            return Me;
        }

        public async Task<bool> Me(PatientReq viewuser)
        {
            var Request = new Request();
            var Requestclient = new Requestclient();

            Request.Userid = viewuser.Userid;
            Request.Requesttypeid = 1;
            Request.Firstname = viewuser.Firstname;
            Request.Lastname = viewuser.Lastname;
            Request.Email = viewuser.Email;
            Request.Phonenumber = viewuser.Phonenumber;
            Request.Createddate = DateTime.Now;
            Request.Status = 2;

            _halloDocDbContext.Requests.Add(Request);
            await _halloDocDbContext.SaveChangesAsync();

            Requestclient.Requestid = Request.Requestid;
            Requestclient.Address = viewuser.Street + viewuser.City + viewuser.Zipcode + viewuser.State;
            Requestclient.Email = viewuser.Email;
            Requestclient.Firstname = viewuser.Firstname;
            Requestclient.Intdate = viewuser.BirthDate.Day;
            Requestclient.Strmonth = viewuser.BirthDate.Month.ToString();
            Requestclient.Intyear = viewuser.BirthDate.Year;

            _halloDocDbContext.Requestclients.Add(Requestclient);
            await _halloDocDbContext.SaveChangesAsync();

            viewuser.UploadFile = UploadFile(viewuser.Filename, Request.Requestid);

            var requestwisefile = new Requestwisefile
            {
                Requestid = Request.Requestid,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };
            _halloDocDbContext.Requestwisefiles.Add(requestwisefile);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PatientReq> SomeOneElse(int Id)
        {
            var someOneElse = await _halloDocDbContext.Users
                .Where(x => x.Userid == Convert.ToInt32(Id))
                                .Select(r => new PatientReq
                                {
                                    Firstname = r.Firstname,
                                    Lastname = r.Lastname,
                                    Phonenumber = r.Mobile,
                                    Email = r.Email,
                                    BirthDate = new DateTime((int)r.Intyear, Convert.ToInt32(r.Strmonth.Trim()), (int)r.Intdate),

                                })
                                .FirstOrDefaultAsync();

            return someOneElse;
        }

        public async Task<bool> SomeOneElse(PatientReq viewuser)
        {
            var Request = new Request();
            var Req = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);
            var Requestclient = new Requestclient();

            Request.Requestid = Req + 1;
            Request.Requesttypeid = 2;
            Request.Userid = viewuser.Userid;
            Request.Firstname = viewuser.Firstname;
            Request.Lastname = viewuser.Lastname;
            Request.Email = viewuser.Email;
            Request.Phonenumber = viewuser.Phonenumber;
            Request.Createddate = DateTime.Now;
            Request.Status = 2;

            _halloDocDbContext.Requests.Add(Request);
            await _halloDocDbContext.SaveChangesAsync();

            Requestclient.Requestid = Request.Requestid;
            Requestclient.Address = viewuser.Street;
            Requestclient.Email = viewuser.Email;
            Requestclient.Firstname = viewuser.Firstname;
            Requestclient.Intdate = viewuser.BirthDate.Day;
            Requestclient.Strmonth = viewuser.BirthDate.Month.ToString();
            Requestclient.Intyear = viewuser.BirthDate.Year;

            _halloDocDbContext.Requestclients.Add(Requestclient);
            await _halloDocDbContext.SaveChangesAsync();

            viewuser.UploadFile = UploadFile(viewuser.Filename, Request.Requestid);

            var requestwisefile = new Requestwisefile
            {
                Requestid = Request.Requestid,
                Filename = viewuser.UploadFile,
                Createddate = DateTime.Now,
            };

            _halloDocDbContext.Requestwisefiles.Add(requestwisefile);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public string UploadFile(IFormFile UploadFile, int Requestid)
        {
            string filePath = null;
            if (UploadFile != null && UploadFile.Length > 0)
            {
                var fileName = Path.GetFileName(UploadFile.FileName);
                filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "UploadFiles", fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    UploadFile.CopyTo(fileStream);
                }
            }
            return filePath;
        }

        public async Task<Profile> Profile(int Id)
        {
            var profile = await (from u in _halloDocDbContext.Users
                                 where u.Userid == Id
                                 select new Profile()
                                 {
                                     Userid = u.Userid,
                                     Firstname = u.Firstname,
                                     Lastname = u.Lastname,
                                     Phonenumber = u.Mobile,
                                     Email = u.Email,
                                     Street = u.Street,
                                     State = u.State,
                                     City = u.City,
                                     Zipcode = u.Zipcode,
                                     Regions = _halloDocDbContext.Regions.ToList(),
                                     BirthDate = new DateTime((int)u.Intyear, Convert.ToInt32(u.Strmonth.Trim()), (int)u.Intdate),
                                 }).SingleOrDefaultAsync();

            return profile;
        }

        public async Task<bool> Profile(Profile viewuser)
        {
            User x = await _halloDocDbContext.Users.FindAsync(viewuser.Userid);

            x.Firstname = viewuser.Firstname;
            x.Lastname = viewuser.Lastname;
            x.Email = viewuser.Email;
            x.Mobile = viewuser.Phonenumber;
            x.Street = viewuser.Street;
            x.City = viewuser.City;
            x.State = viewuser.State;
            x.Zipcode = viewuser.Zipcode;
            x.Createddate = DateTime.Now;
            x.Status = 2;
            x.Intdate = viewuser.BirthDate.Day;
            x.Strmonth = viewuser.BirthDate.Month.ToString();
            x.Intyear = viewuser.BirthDate.Year;
            x.Regionid = _halloDocDbContext.Regions.Where(x => x.Name == viewuser.State).Select(x => x.Regionid).SingleOrDefault();

            _halloDocDbContext.Users.Update(x);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public bool Upload(IFormFile Filename, int Requestid)
        {

            if (Filename != null && Filename.Length > 0)
            {
                var fileName = Path.GetFileName(Filename.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "UploadFiles", fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    Filename.CopyTo(fileStream);
                }

                var data2 = new Requestwisefile()
                {
                    Requestid = Requestid,
                    Filename = Filename.FileName,
                    Createddate = DateTime.Now,
                };

                _halloDocDbContext.Requestwisefiles.Add(data2);
                _halloDocDbContext.SaveChanges();

                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
