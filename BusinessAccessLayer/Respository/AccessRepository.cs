using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Access;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class AccessRepository:IAccessRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;

        public AccessRepository(HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
        }

        public async Task<Access> Access()
        {
            var ea = from rl in _halloDocDbContext.Roles
                     join atype in _halloDocDbContext.Accounttypes
                     on rl.Accounttype equals atype.Id
                     select new AccessList
                     {
                         Roleid = rl.Roleid,
                         Name = rl.Name,
                         AccName = atype.Accounttype1,
                         Createddate = rl.Createddate,
                     };


            var access = new Access()
            {
                AccessList = ea,
                Roles = _halloDocDbContext.Roles.ToList(),
                accountType = _halloDocDbContext.Accounttypes.ToList(),
            };

            return access;
        }

        public async Task<Access> CreateAccess()
        {
            var access = new Access();

            access.accountType = await _halloDocDbContext.Accounttypes.ToListAsync();
            access.menu = await _halloDocDbContext.Menus.ToListAsync();

            return access;
        }

        //public async List<string> CreateAccessList(int accountType)
        //{
        //    var menu = await _halloDocDbContext.Menus.Where(x => x.Accounttype == accountType).ToListAsync();

        //    return menu;
        //}

        public async Task<bool> CreateAccess(string checkBox, short accId, string name, int userid)
        {
            var aspuserid = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == Convert.ToString(userid)).FirstOrDefaultAsync();

            var role = new Role();

            role.Name = name;
            role.Accounttype = accId;
            role.Createddate = DateTime.Now;
            role.Isdeleted = false;
            role.Createdby = aspuserid.Username;

            _halloDocDbContext.Roles.Add(role);
            await _halloDocDbContext.SaveChangesAsync();

            List<int> List = checkBox.Split(", ").Select(int.Parse).ToList();

            foreach (int x in List)
            {
                var roleMenu = new Rolemenu()
                {
                    Roleid = role.Roleid,
                    Menuid = x
                };

                _halloDocDbContext.Rolemenus.Add(roleMenu);
                await _halloDocDbContext.SaveChangesAsync();
            }

            return true;
        }

        public async Task<Access> EditAccess(int id)
        {
            var role = await _halloDocDbContext.Roles.Where(x => x.Roleid == id).FirstOrDefaultAsync();
            List<int?> roleList = await _halloDocDbContext.Rolemenus.Where(x => x.Roleid == id).Select(y => y.Menuid).ToListAsync();
            
            var access = new Access();
            var ca = new CreateAccess();

            access.accountType = _halloDocDbContext.Accounttypes.ToList();
            access.menu = _halloDocDbContext.Menus.ToList();
            ca.Roleid = role.Roleid;
            ca.Name = role.Name;
            ca.AccId = role.Accounttype;
            access.CreateAccess = ca;
            access.List = roleList;

            return access;
        }

        public async Task<bool> EditAccess(Access acc)
        {
            var role = await _halloDocDbContext.Roles.Where(x => x.Roleid == acc.CreateAccess.Roleid).SingleOrDefaultAsync();

            role.Name = acc.CreateAccess.Name;
            role.Modifiedby = acc.CreateAccess.Username;
            role.Modifieddate = DateTime.Now;
            role.Accounttype = acc.CreateAccess.AccId;
            role.Isdeleted = false;

            _halloDocDbContext.Roles.Update(role);
            await _halloDocDbContext.SaveChangesAsync();


            List<int> List = acc.CreateAccess.CheckBoxList.Split(", ").Select(int.Parse).ToList();

            _halloDocDbContext.Rolemenus.RemoveRange(_halloDocDbContext.Rolemenus.Where(z => z.Roleid == acc.CreateAccess.Roleid));
            await _halloDocDbContext.SaveChangesAsync();

            foreach (int x in List)
            {
                var ar = new Rolemenu()
                {
                    Menuid = x,
                    Roleid = acc.CreateAccess.Roleid
                };

                _halloDocDbContext.Rolemenus.Add(ar);
                await _halloDocDbContext.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> DeleteAccess(int id)
        {
            _halloDocDbContext.Rolemenus.RemoveRange(_halloDocDbContext.Rolemenus.Where(z => z.Roleid == id));
            await _halloDocDbContext.SaveChangesAsync();

            _halloDocDbContext.Roles.RemoveRange(_halloDocDbContext.Roles.Where(z => z.Roleid == id));
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Access> AdminAccount()
        {
            var access = new Access();

            access.Regions = await _halloDocDbContext.Regions.ToListAsync();
            access.Roles = await _halloDocDbContext.Roles.ToListAsync();

            return access;
        }

        public async Task<bool> AdminAccount(AdminAccount data)
        {
            var adminCount = await _halloDocDbContext.Admins.CountAsync();
            var aspCount = await _halloDocDbContext.Aspnetusers.CountAsync();
            var admin = new Admin();
            var asp = new Aspnetuser();

            asp.Id = Convert.ToString(aspCount + 1);
            asp.Username = data.UserName;
            asp.Passwordhash = data.Password;
            asp.Createddate = DateTime.Now;
            asp.Email = data.Email;

            _halloDocDbContext.Aspnetusers.Add(asp);
            await _halloDocDbContext.SaveChangesAsync();

            admin.Adminid = adminCount + 1;
            admin.Aspnetuserid = data.Aspnetuserid;
            admin.Roleid = data.Roleid;
            admin.Firstname = data.Firstname;
            admin.Lastname = data.Lastname;
            admin.Email = data.Email;
            admin.Mobile = data.Mobile;
            admin.Address1 = data.Address1;
            admin.Address2 = data.Address2;
            admin.City = data.City;
            admin.Zip = data.Zipcode;
            admin.Createdby = data.Aspnetuserid;
            admin.Createddate = DateTime.Now;
            admin.Regionid = data.Regionid;

            _halloDocDbContext.Admins.Add(admin);
            await _halloDocDbContext.SaveChangesAsync();

            List<int> List = data.CheckBoxList.Split(", ").Select(int.Parse).ToList();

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

        public async Task<Access> UserAccess()
        {
            var ua = from adm in _halloDocDbContext.Admins
                     join rl in _halloDocDbContext.Roles
                     on adm.Roleid equals rl.Roleid
                     join st in _halloDocDbContext.Statuses
                     on adm.Status equals Convert.ToInt16(st.Id)
                     join acctype in _halloDocDbContext.Accounttypes
                     on rl.Accounttype equals Convert.ToInt16(acctype.Id)
                     select new UserAccess()
                     {
                         AdminId = adm.Adminid,
                         AccountType = acctype.Accounttype1,
                         AccountPOC = adm.Firstname + " " + adm.Lastname,
                         PhoneNumber = adm.Mobile,
                         Status = st.Name,
                     };

            var acc = new Access()
            {
                UserAccess = ua,
                Roles = _halloDocDbContext.Roles.ToList(),
            };

            return acc;
        }

        public async Task<Access> EditUserAccess(int id)
        {
            var admin = await _halloDocDbContext.Admins.Where(x => x.Adminid == id).SingleOrDefaultAsync();
            var asp = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == admin.Aspnetuserid).SingleOrDefaultAsync();
            var data = new EditAdminAccount();

            data.UserName = asp.Username;
            data.Adminid = id;
            data.Firstname = admin.Firstname;
            data.Lastname = admin.Lastname;
            data.Email = admin.Email;
            data.Roleid = admin.Roleid;
            data.Mobile = admin.Mobile;
            data.Address1 = admin.Address1;
            data.Address2 = admin.Address2;
            data.City = admin.City;
            data.Zipcode = admin.Zip;
            data.Regionid = admin.Regionid;

            List<int?> List = await _halloDocDbContext.Adminregions.Where(x => x.Adminid == admin.Adminid).Select(x => x.Regionid).ToListAsync();

            var acc = new Access()
            {
                EditAdminAccount = data,
                Roles = _halloDocDbContext.Roles.ToList(),
                Regions = _halloDocDbContext.Regions.ToList(),
                List = List,
            };

            return acc;
        }

        public async Task<bool> EditUserAccess(Access data)
        {
            var admin = await _halloDocDbContext.Admins.Where(x => x.Adminid == data.EditAdminAccount.Adminid).SingleOrDefaultAsync();
            var asp = await _halloDocDbContext.Aspnetusers.Where(x => x.Id == data.EditAdminAccount.Aspnetuserid).SingleOrDefaultAsync();

            asp.Username = data.EditAdminAccount.UserName;
            asp.Modifieddate = DateTime.Now;
            asp.Email = data.EditAdminAccount.Email;

            _halloDocDbContext.Aspnetusers.Update(asp);
            await _halloDocDbContext.SaveChangesAsync();

            admin.Roleid = data.EditAdminAccount.Roleid;
            admin.Firstname = data.EditAdminAccount.Firstname;
            admin.Lastname = data.EditAdminAccount.Lastname;
            admin.Email = data.EditAdminAccount.Email;
            admin.Mobile = data.EditAdminAccount.Mobile;
            admin.Address1 = data.EditAdminAccount.Address1;
            admin.Address2 = data.EditAdminAccount.Address2;
            admin.City = data.EditAdminAccount.City;
            admin.Zip = data.EditAdminAccount.Zipcode;
            admin.Modifieddate = DateTime.Now;
            admin.Regionid = data.EditAdminAccount.Regionid;

            _halloDocDbContext.Admins.Update(admin);
            await _halloDocDbContext.SaveChangesAsync();

            if (data.EditAdminAccount.CheckBoxList != null)
            {
                List<int> List = data.EditAdminAccount.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                _halloDocDbContext.Adminregions.RemoveRange(_halloDocDbContext.Adminregions.Where(z => z.Adminid == data.EditAdminAccount.Adminid));
                await _halloDocDbContext.SaveChangesAsync();

                foreach (int x in List)
                {
                    var ar = new Adminregion()
                    {
                        Regionid = x,
                        Adminid = admin.Adminid,
                    };

                    _halloDocDbContext.Adminregions.Update(ar);
                    await _halloDocDbContext.SaveChangesAsync();
                }
            }

            return true;
        }
    }
}
