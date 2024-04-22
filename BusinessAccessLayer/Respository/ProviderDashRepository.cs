using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessAccessLayer.Respository
{
    public class ProviderDashRepository : IProviderDashRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public ProviderDashRepository(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfi)
        {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfi;
        }

        public async Task<CombineReq> ProviderDash(int Id)
        {
            var Newquery = from ReqClient in _halloDocDbContext.Requestclients
                           join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                           where Req.Status == 2 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null && Req.Accepteddate == null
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
                               where Req.Status == 2 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null && Req.Accepteddate != null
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
                              where Req.Status == 3 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null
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
                                where Req.Status == 4 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null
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

            var combineReqs = new CombineReq();

            combineReqs.Physicians = await _halloDocDbContext.Physicians.ToListAsync();
            combineReqs.Regions = await _halloDocDbContext.Regions.ToListAsync();
            combineReqs.CaseTags = await _halloDocDbContext.Casetags.ToListAsync();
            combineReqs.New = Newquery;
            combineReqs.Pending = Pendingquery;
            combineReqs.Active = Activequery;
            combineReqs.Conclude = Concludequery;

            return combineReqs;
        }

        public async Task<Main> MyProfileP(int id)
        {
            var main = new Main();
            var profile = new MyProfile();

            main.Regions = await _halloDocDbContext.Regions.ToListAsync();
            main.Roles = await _halloDocDbContext.Roles.ToListAsync();

            if (id != null)
            {
                var phy = await _halloDocDbContext.Physicians.Where(x => x.Aspnetuserid == Convert.ToString(id)).FirstOrDefaultAsync();
                var aspnetuser = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(id)).FirstOrDefaultAsync();
                var region = await _halloDocDbContext.Regions.Where(x => x.Regionid == phy.Regionid).FirstOrDefaultAsync();
                List<int> PhyList = await _halloDocDbContext.Physicianregions.Where(x => x.Physicianid == phy.Physicianid).Select(x => x.Regionid).ToListAsync();

                profile.Phyid = phy.Physicianid;
                profile.Aspnetuserid = Convert.ToString(id);
                profile.UserName = aspnetuser.Username;
                profile.Firstname = phy.Firstname;
                profile.Lastname = phy.Lastname;
                profile.Email = phy.Email;
                profile.Mobile = phy.Mobile;
                profile.Address1 = phy.Address1;
                profile.Address2 = phy.Address2;
                profile.City = phy.City;
                profile.Zipcode = phy.Zip;
                profile.Regionid = phy.Regionid;
                profile.AltMobile = phy.Altphone;
                profile.Roleid = phy.Roleid;
                profile.Status = phy.Status;
                profile.UserName = aspnetuser.Username;
                profile.Modifieddate = DateTime.Now;
                main.List = PhyList;
                main.Profile = profile;

                return main;
            }
            else
            {
                return main;
            }
        }

        public async Task<bool> MyProfileP(Main mpf)
        {
            if (mpf.Profile.profilecount == 1)
            {
                var phy = await _halloDocDbContext.Physicians.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();
                var aspnetuser = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                aspnetuser.Username = mpf.Profile.UserName;

                _halloDocDbContext.Aspnetusers.Update(aspnetuser);
                await _halloDocDbContext.SaveChangesAsync();

                phy.Aspnetuserid = mpf.Profile.Aspnetuserid;
                phy.Roleid = mpf.Profile.Roleid;
                phy.Status = mpf.Profile.Status;

                _halloDocDbContext.Physicians.Update(phy);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else if (mpf.Profile.profilecount == 2)
            {
                var phy = await _halloDocDbContext.Physicians.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                phy.Firstname = mpf.Profile.Firstname;
                phy.Lastname = mpf.Profile.Lastname;
                phy.Email = mpf.Profile.Email;
                phy.Mobile = mpf.Profile.Mobile;

                _halloDocDbContext.Physicians.Update(phy);
                await _halloDocDbContext.SaveChangesAsync();

                List<int> List = mpf.Profile.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                _halloDocDbContext.Physicianregions.RemoveRange(_halloDocDbContext.Physicianregions.Where(z => z.Physicianid == mpf.Profile.Phyid));
                await _halloDocDbContext.SaveChangesAsync();

                foreach (int x in List)
                {
                    var pr = new Physicianregion()
                    {
                        Regionid = x,
                        Physicianid = phy.Physicianid,
                    };

                    _halloDocDbContext.Physicianregions.Add(pr);
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }
            else if (mpf.Profile.profilecount == 3)
            {
                var phy = await _halloDocDbContext.Physicians.Where(x => x.Aspnetuserid == Convert.ToString(mpf.Profile.Aspnetuserid)).FirstOrDefaultAsync();

                phy.Address1 = mpf.Profile.Address1;
                phy.Address2 = mpf.Profile.Address2;
                phy.City = mpf.Profile.City;
                phy.Zip = mpf.Profile.Zipcode;
                phy.Altphone = mpf.Profile.AltMobile;

                _halloDocDbContext.Physicians.Update(phy);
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

        public async Task<CreateReq> CreateReqP()
        {
            CreateReq createReq = new CreateReq()
            {
              Regions = await _halloDocDbContext.Regions.ToListAsync()
            };

            return createReq;
        }

        public async Task<bool> CreateReqP(CreateReq data)
        {
            var ReqId = await _halloDocDbContext.Requests.MaxAsync(x => x.Requestid);
            var Req = new Request();

            Req.Requestid = ReqId+1;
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

            ReqClient.Requestid = ReqId+1;
            ReqClient.Firstname = "Physician";
            ReqClient.Street = data.Street;
            ReqClient.City = data.City;
            ReqClient.State = data.State;
            ReqClient.Zipcode = data.Zipcode;

            _halloDocDbContext.Requestclients.Add(ReqClient);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SendLinkP(CombineReq cr)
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
