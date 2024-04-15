using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin.Provider;
using DataAccessLayer.ViewModels.Admin.Scheduling;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class ProviderRepository:IProviderRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public ProviderRepository(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfiguration) {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfiguration;
        }
        public async Task<Providers> Provider()
        {
            var sp = from phy in _halloDocDbContext.Physicians
                     join reg in _halloDocDbContext.Regions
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

            List<int> IsNoti = _halloDocDbContext.Physiciannotifications.Where(x => x.Isnotificationstopped == true).Select(x => x.Physicianid).ToList();

            var provider = new Providers
            {
                subProvider = sp,
                IsNoti = IsNoti,
                Regions = await _halloDocDbContext.Regions.ToListAsync()
            };

            return provider;
        }

        public async Task<bool> Providers(int id)
        {
            var phyNoti = await _halloDocDbContext.Physiciannotifications.Where(x => x.Physicianid == id).FirstOrDefaultAsync();

            var pNoti = new Physiciannotification();

            if (phyNoti == null)
            {
                pNoti.Physicianid = id;
                pNoti.Isnotificationstopped = true;

                _halloDocDbContext.Physiciannotifications.Add(pNoti);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else if (phyNoti.Isnotificationstopped == false)
            {
                phyNoti.Isnotificationstopped = true;

                _halloDocDbContext.Physiciannotifications.Update(phyNoti);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                phyNoti.Isnotificationstopped = false;

                _halloDocDbContext.Physiciannotifications.Update(phyNoti);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
        }

        public async Task<bool> ContactProvider(string msg, int id)
        {
            var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == id).SingleOrDefaultAsync();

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
            _halloDocDbContext.Emaillogs.Add(emailLog);

            _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "Contact Provider", "Send Mail to Provider");

            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Providers> EditProvider(int id)
        {
            var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == id).FirstOrDefaultAsync();
            List<int?> List = await _halloDocDbContext.Physicianregions.Where(x => x.Physicianid == phy.Physicianid).Select(x => x.Regionid).ToListAsync();
            var asp = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == phy.Aspnetuserid).FirstOrDefaultAsync();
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
            pro.Regions = _halloDocDbContext.Regions.ToList();
            pro.Roles = _halloDocDbContext.Roles.ToList();
            pro.List = List;
            cp.Status = phy.Status;
            cp.Roleid = phy.Roleid;
            cp.IsAgreementDoc = phy.Isagreementdoc;
            cp.IsBackgroundCheck = phy.Isbackgrounddoc;
            cp.IsDisclosure = phy.Isnondisclosuredoc;
            cp.IsHippa = phy.Iscredentialdoc;
            cp.IsLicenseDoc = phy.Islicensedoc;
            pro.CProvider = cp;

            return pro;
        }

        public async Task<bool> EditProvider(Providers data)
        {
            if (data.CProvider.providercount == 1)
            {
                var asp = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == data.CProvider.Aspnetuserid).SingleOrDefaultAsync();

                asp.Username = data.CProvider.UserName;
                asp.Passwordhash = data.CProvider.Password;
                asp.Modifieddate = DateTime.Now;
                asp.Email = data.CProvider.Email;

                _halloDocDbContext.Aspnetusers.Update(asp);
                await _halloDocDbContext.SaveChangesAsync();

                var cp = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

                cp.Roleid = data.CProvider.Roleid;
                cp.Status = data.CProvider.Status;

                _halloDocDbContext.Physicians.Update(cp);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }

            else if (data.CProvider.providercount == 2)
            {
                var cp = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

                cp.Firstname = data.CProvider.Firstname;
                cp.Lastname = data.CProvider.Lastname;
                cp.Email = data.CProvider.Email;
                cp.Syncemailaddress = data.CProvider.SynEmail;
                cp.Mobile = data.CProvider.Mobile;
                cp.Medicallicense = data.CProvider.MedicalLicense;
                cp.Npinumber = data.CProvider.NPInumber;
                cp.Modifiedby = data.CProvider.Aspnetuserid;
                cp.Modifieddate = DateTime.Now;

                _halloDocDbContext.Physicians.Update(cp);
                await _halloDocDbContext.SaveChangesAsync();

                if (data.CProvider.CheckBoxList != null)
                {
                    List<int> List = data.CProvider.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                    _halloDocDbContext.Physicianregions.RemoveRange(_halloDocDbContext.Physicianregions.Where(z => z.Physicianid == data.CProvider.Physicianid));
                    await _halloDocDbContext.SaveChangesAsync();

                    foreach (int x in List)
                    {

                        var ar = new Physicianregion()
                        {
                            Regionid = x,
                            Physicianid = cp.Physicianid
                        };

                        _halloDocDbContext.Physicianregions.Add(ar);
                        await _halloDocDbContext.SaveChangesAsync();
                    }
                }

                return true;
            }

            else if (data.CProvider.providercount == 3)
            {
                var phyCount = await _halloDocDbContext.Physicians.CountAsync();
                var cp = new Physician();
                var Phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == data.CProvider.Physicianid).SingleOrDefaultAsync();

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

                _halloDocDbContext.Physicians.Update(cp);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }

            else if (data.CProvider.providercount == 4)
            {
                var phyCount = await _halloDocDbContext.Physicians.CountAsync();
                var cp = new Physician();

                cp.Businessname = data.CProvider.BusinessName;
                cp.Businesswebsite = data.CProvider.BusinessWebsite;
                cp.Adminnotes = data.CProvider.AdminNotes;

                _halloDocDbContext.Physicians.Update(cp);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }

            else
            {
                return false;
            }
        }

        public async Task<bool> DeletePhysician(int id)
        {
            var phy = from r in _halloDocDbContext.Physicians
                      select new Physician
                      {
                          Isdeleted = true,
                      };

            _halloDocDbContext.Physicians.UpdateRange(phy);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Providers> CreateProvider(int aspid)
        {
            var phy = await _halloDocDbContext.Physicians.CountAsync();
            var cp = new CreateProvider();
            var pro = new Providers();

            cp.Physicianid = phy + 1;
            cp.Aspnetuserid = Convert.ToString(aspid);
            pro.Regions = await _halloDocDbContext.Regions.ToListAsync();
            pro.Roles = await _halloDocDbContext.Roles.ToListAsync();
            pro.CProvider = cp;

            return pro;
        }

        public async Task<bool> CreateProvider(Providers data)
        {
            if (data.CProvider.UserName != null)
            {
                // Aspnetuser
                var aspCount = await _halloDocDbContext.Aspnetusers.CountAsync();
                var asp = new Aspnetuser();

                asp.Id = Convert.ToString(aspCount + 1);
                asp.Username = data.CProvider.UserName;
                asp.Passwordhash = data.CProvider.Password;
                asp.Createddate = DateTime.Now;
                asp.Email = data.CProvider.Email;

                _halloDocDbContext.Aspnetusers.Add(asp);
                await _halloDocDbContext.SaveChangesAsync();

                // Physician
                var phyCount = await _halloDocDbContext.Physicians.CountAsync();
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

                _halloDocDbContext.Physicians.Add(cp);
                await _halloDocDbContext.SaveChangesAsync();

                // Physician Region
                List<int> List = data.CProvider.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                foreach (int x in List)
                {
                    var ar = new Physicianregion()
                    {
                        Regionid = x,
                        Physicianid = cp.Physicianid
                    };

                    _halloDocDbContext.Physicianregions.Add(ar);
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<Scheduling> Scheduling()
        {
            var sch = new Scheduling()
            {
                Regions = await _halloDocDbContext.Regions.ToListAsync(),
                Physicians = await _halloDocDbContext.Physicians.ToListAsync()
            };

            return sch;
        }

        public async Task<bool> Day()
        {
            var day = from sft in _halloDocDbContext.Shifts
                      join sftDtl in _halloDocDbContext.Shiftdetails
                      on sft.Shiftid equals sftDtl.Shiftid
                      select new Day()
                      {
                          date = sft.Startdate.Day,
                          hr = sftDtl.Starttime.Hour,
                      };

            var sch = new Scheduling()
            {
                Day = day,
                Physicians = await _halloDocDbContext.Physicians.ToListAsync()
            };

            return true;
        }

        public async Task<bool> Week()
        {
            var sch = new Scheduling()
            {
                Physicians = await _halloDocDbContext.Physicians.ToListAsync()
            };

            return true;
        }

        public async Task<bool> CreateShift(Scheduling sch)
        {
            var asp = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == sch.CreateShift.CreatedBy).SingleOrDefaultAsync();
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

            _halloDocDbContext.Shifts.Add(shift);
            await _halloDocDbContext.SaveChangesAsync();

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

            _halloDocDbContext.Shiftdetails.Add(shiftDetail);
            await _halloDocDbContext.SaveChangesAsync();

            var shiftReg = new Shiftdetailregion()
            {
                Shiftdetailid = shiftDetail.Shiftdetailid,
                Regionid = sch.CreateShift.RegionId,
                Isdeleted = false
            };

            _halloDocDbContext.Shiftdetailregions.Add(shiftReg);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PhysicianUpload(IFormFile Filename, int Physicianid)
        {
            if (Filename != null && Filename.Length > 0)
            {
                var file = await _halloDocDbContext.Physicianfiles.Where(x => x.Physicianid == Physicianid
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

                    _halloDocDbContext.Physicianfiles.Add(phyFile);
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }

            return false;
        }

        public async Task<bool> OnBoardingUpload(IFormFile Filename, int Physicianid, int OnBoard)
        {
            if (Filename != null && Filename.Length > 0)
            {
                var file = await _halloDocDbContext.Onboardingfiles.Where(x => x.Physicianid == Physicianid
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
                        var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                        phy.Isagreementdoc = true;

                        _halloDocDbContext.Physicians.Update(phy);
                        await _halloDocDbContext.SaveChangesAsync();
                    }
                    else if (OnBoard == 2)
                    {
                        var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                        phy.Isbackgrounddoc = true;

                        _halloDocDbContext.Physicians.Update(phy);
                        await _halloDocDbContext.SaveChangesAsync();
                    }
                    else if (OnBoard == 3)
                    {
                        var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                        phy.Iscredentialdoc = true;

                        _halloDocDbContext.Physicians.Update(phy);
                        await _halloDocDbContext.SaveChangesAsync();
                    }
                    else if (OnBoard == 4)
                    {
                        var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                        phy.Isnondisclosuredoc = true;

                        _halloDocDbContext.Physicians.Update(phy);
                        await _halloDocDbContext.SaveChangesAsync();
                    }
                    else if (OnBoard == 5)
                    {
                        var phy = await _halloDocDbContext.Physicians.Where(x => x.Physicianid == Physicianid).SingleOrDefaultAsync();

                        phy.Islicensedoc = true;

                        _halloDocDbContext.Physicians.Update(phy);
                        await _halloDocDbContext.SaveChangesAsync();
                    }

                    var phyFile = new Onboardingfile()
                    {
                        Physicianid = Physicianid,
                        Filename = Filename.FileName,
                        Filetype = OnBoard,
                    };

                    _halloDocDbContext.Onboardingfiles.Add(phyFile);
                    await _halloDocDbContext.SaveChangesAsync();
                }

                return true;
            }

            return false;
        }

        public async Task<string> ViewDoc(int OnBoard, int Physicianid)
        {
            var phyFile = await _halloDocDbContext.Onboardingfiles.Where(x => x.Physicianid == Physicianid && x.Filetype == OnBoard).Select(x => x.Filename).FirstOrDefaultAsync();

            if (phyFile != null)
            {
                var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "OnBoardingFile", phyFile);

                return FilePath;
            }
            return phyFile;
        }
    }
}
