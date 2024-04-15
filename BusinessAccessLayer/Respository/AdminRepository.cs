 using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public AdminRepository(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfiguration)
        {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfiguration;
        }

        public async Task<CombineReq> AdminDashboard(int Id)
        {
            var Newquery = from ReqClient in _halloDocDbContext.Requestclients
                           join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 1 && Req.Isdeleted != true && Req.Userid == Id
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

            var Pendingquery = from ReqClient in _halloDocDbContext.Requestclients
                               join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                               join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                               where Req.Status == 2 && Req.Isdeleted != true && Req.Userid == Id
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

            var Activequery = from ReqClient in _halloDocDbContext.Requestclients
                              join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                              join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                              where Req.Status == 3 && Req.Isdeleted != true && Req.Userid == Id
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

            var Concludequery = from ReqClient in _halloDocDbContext.Requestclients
                                join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                where Req.Status == 4 && Req.Isdeleted != true && Req.Userid == Id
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

            var ToClosequery = from ReqClient in _halloDocDbContext.Requestclients
                               join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                               join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                               where Req.Status == 5 && Req.Isdeleted != true && Req.Userid == Id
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

            var UnPaidquery = from ReqClient in _halloDocDbContext.Requestclients
                              join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                              join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                              where Req.Status == 6 && Req.Isdeleted != true && Req.Userid == Id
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

            combineReqs.Physicians = await _halloDocDbContext.Physicians.ToListAsync();
            combineReqs.Regions = await _halloDocDbContext.Regions.ToListAsync();
            combineReqs.CaseTags = await _halloDocDbContext.Casetags.ToListAsync();
            combineReqs.New = Newquery;
            combineReqs.Pending = Pendingquery;
            combineReqs.Active = Activequery;
            combineReqs.Conclude = Concludequery;
            combineReqs.ToClose = ToClosequery;
            combineReqs.UnPaid = UnPaidquery;

            return combineReqs;
        }

        public async Task<Main> MyProfile(int id)
        {
            var main = new Main();
            var profile = new MyProfile();

            main.Regions = await _halloDocDbContext.Regions.ToListAsync();
            main.Roles = await _halloDocDbContext.Roles.ToListAsync();

            if (id != null)
            {
                var admin = await _halloDocDbContext.Admins.Where(x => x.Aspnetuserid == Convert.ToString(id)).FirstOrDefaultAsync();
                var aspnetuser = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(id)).FirstOrDefaultAsync();
                var region = await _halloDocDbContext.Regions.Where(x => x.Regionid == admin.Regionid).FirstOrDefaultAsync();
                List<int?> AdminList = await _halloDocDbContext.Adminregions.Where(x => x.Adminid == admin.Adminid).Select(x => x.Regionid).ToListAsync();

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
                profile.UserName = aspnetuser.Username;
                profile.Modifieddate = DateTime.Now;
                main.List = AdminList;
                main.Profile = profile;

                return main;
            }
            else
            {
                return main;
            }
        }

        public async Task<bool> MyProfile(Main mpf)
        {
            if (mpf.Profile.profilecount == 1)
            {
                var admin = await _halloDocDbContext.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();
                var aspnetuser = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                aspnetuser.Username = mpf.Profile.UserName;

                _halloDocDbContext.Aspnetusers.Update(aspnetuser);
                await _halloDocDbContext.SaveChangesAsync();

                admin.Aspnetuserid = mpf.Profile.Aspnetuserid;
                admin.Roleid = mpf.Profile.Roleid;
                admin.Status = mpf.Profile.Status;

                _halloDocDbContext.Admins.Update(admin);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else if (mpf.Profile.profilecount == 2)
            {
                var admin = await _halloDocDbContext.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                admin.Firstname = mpf.Profile.Firstname;
                admin.Lastname = mpf.Profile.Lastname;
                admin.Email = mpf.Profile.Email;
                admin.Mobile = mpf.Profile.Mobile;

                _halloDocDbContext.Admins.Update(admin);
                await _halloDocDbContext.SaveChangesAsync();

                List<int> List = mpf.Profile.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                _halloDocDbContext.Adminregions.RemoveRange(_halloDocDbContext.Adminregions.Where(z => z.Adminid == mpf.Profile.Adminid));
                await _halloDocDbContext.SaveChangesAsync();

                foreach (int x in List)
                {
                    var ar = new Adminregion()
                    {
                        Regionid = x,
                        Adminid = admin.Adminid,
                    };

                    _halloDocDbContext.Adminregions.Add(ar);
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }
            else if (mpf.Profile.profilecount == 3)
            {
                var admin = await _halloDocDbContext.Admins.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                admin.Address1 = mpf.Profile.Address1;
                admin.Address2 = mpf.Profile.Address2;
                admin.City = mpf.Profile.City;
                admin.Zip = mpf.Profile.Zipcode;
                admin.Altphone = mpf.Profile.AltMobile;

                _halloDocDbContext.Admins.Update(admin);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else if (mpf.Profile.profilecount == 4)
            {
                var aspnetuser = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                aspnetuser.Passwordhash = mpf.Profile.Password;

                _halloDocDbContext.Aspnetusers.Update(aspnetuser);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<bool> CreateReq(CreateReq data)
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

            _halloDocDbContext.Requests.Add(Req);
            await _halloDocDbContext.SaveChangesAsync();

            var ReqClient = new Requestclient();

            ReqClient.Requestid = Req.Requestid;
            ReqClient.Firstname = "Admin-rj";
            ReqClient.Street = data.Street;
            ReqClient.City = data.City;
            ReqClient.State = data.State;
            ReqClient.Zipcode = data.Zipcode;

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SendLink(CombineReq cr)
        {
            var req = await _halloDocDbContext.Requests.Where(x => x.Firstname == cr.SendLink.Firstname).FirstOrDefaultAsync();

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
            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "SendLink", "Send Mail to Patient for Submitting Request");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }
    }
}
