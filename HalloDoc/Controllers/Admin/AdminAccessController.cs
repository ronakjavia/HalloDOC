using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Access;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminAccessController : Controller
    {
        private readonly HalloDocDbContext db;

        public AdminAccessController(HalloDocDbContext db)
        {
            this.db = db;
        }

        public async Task<IActionResult> Access()
        {
            var ea = from rl in db.Roles
                     join atype in db.Accounttypes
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
                Roles = db.Roles.ToList(),
                accountType = db.Accounttypes.ToList(),
            };

            return View(access);
        }

        public async Task<IActionResult> CreateAccess()
        {
            var access = new Access();

            access.accountType = await db.Accounttypes.ToListAsync();
            access.menu = await db.Menus.ToListAsync();

            return View(access);
        }

        public async Task<IActionResult> CreateAccessList(int accountType)
        {
            var menu = await db.Menus.Where(x => x.Accounttype == accountType).ToListAsync();

            return Json(menu);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccess(string checkBox, short accId, string name, int userid)
        {
            var aspuserid = await db.Aspnetusers.Where(x => x.Id == Convert.ToString(userid)).FirstOrDefaultAsync();

            var role = new Role();

            role.Name = name;
            role.Accounttype = accId;
            role.Createddate = DateTime.Now;
            role.Isdeleted = false;
            role.Createdby = aspuserid.Username;

            db.Roles.Add(role);
            await db.SaveChangesAsync();

            List<int> List = checkBox.Split(", ").Select(int.Parse).ToList();

            foreach (int x in List)
            {
                var roleMenu = new Rolemenu()
                {
                    Roleid = role.Roleid,
                    Menuid = x
                };

                db.Rolemenus.Add(roleMenu);
                await db.SaveChangesAsync();
            }

            TempData["CreateAccess"] = "Access Created Successfully";
            return RedirectToAction("Access");
        }

        [HttpGet]
        public async Task<IActionResult> EditAccess(int id)
        {
            var role = await db.Roles.Where(x => x.Roleid == id).FirstOrDefaultAsync();
            List<int?> roleList = await db.Rolemenus.Where(x => x.Roleid == id).Select(y => y.Menuid).ToListAsync();
            var access = new Access();
            var ca = new CreateAccess();

            access.accountType = db.Accounttypes.ToList();
            access.menu = db.Menus.ToList();
            ca.Roleid = role.Roleid;
            ca.Name = role.Name;
            ca.AccId = role.Accounttype;
            access.CreateAccess = ca;
            access.List = roleList;

            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> EditAccess(Access acc)
        {
            var role = await db.Roles.Where(x => x.Roleid == acc.CreateAccess.Roleid).SingleOrDefaultAsync();

            role.Name = acc.CreateAccess.Name;
            role.Modifiedby = acc.CreateAccess.Username;
            role.Modifieddate = DateTime.Now;
            role.Accounttype = acc.CreateAccess.AccId;
            role.Isdeleted = false;

            db.Roles.Update(role);
            await db.SaveChangesAsync();


            List<int> List = acc.CreateAccess.CheckBoxList.Split(", ").Select(int.Parse).ToList();

            db.Rolemenus.RemoveRange(db.Rolemenus.Where(z => z.Roleid == acc.CreateAccess.Roleid));
            await db.SaveChangesAsync();

            foreach (int x in List)
            {
                var ar = new Rolemenu()
                {
                    Menuid = x,
                    Roleid = acc.CreateAccess.Roleid
                };

                db.Rolemenus.Add(ar);
                await db.SaveChangesAsync();
            }

            TempData["EditAccess"] = "Access Edited Successfully";
            return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
        }

        public async Task<IActionResult> DeleteAccess(int id)
        {
            db.Rolemenus.RemoveRange(db.Rolemenus.Where(z => z.Roleid == id));
            await db.SaveChangesAsync();

            db.Roles.RemoveRange(db.Roles.Where(z => z.Roleid == id));
            await db.SaveChangesAsync();

            TempData["DeleteAccess"] = "Access Deleted Successfully";
            return RedirectToAction("Access");
        }

        public async Task<IActionResult> AdminAccount()
        {
            var access = new Access();

            access.Regions = await db.Regions.ToListAsync();
            access.Roles = await db.Roles.ToListAsync();

            return View(access);
        }

        [HttpPost]
        public async Task<IActionResult> AdminAccount(AdminAccount data)
        {
            var adminCount = await db.Admins.CountAsync();
            var aspCount = await db.Aspnetusers.CountAsync();
            var admin = new DataAccessLayer.Models.Admin();
            var asp = new Aspnetuser();

            asp.Id = Convert.ToString(aspCount + 1);
            asp.Username = data.UserName;
            asp.Passwordhash = data.Password;
            asp.Createddate = DateTime.Now;
            asp.Email = data.Email;

            db.Aspnetusers.Add(asp);
            await db.SaveChangesAsync();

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

            db.Admins.Add(admin);
            await db.SaveChangesAsync();

            List<int> List = data.CheckBoxList.Split(", ").Select(int.Parse).ToList();

            foreach (int x in List)
            {
                var ar = new Adminregion()
                {
                    Regionid = x,
                    Adminid = admin.Adminid,
                };

                db.Adminregions.Add(ar);
                await db.SaveChangesAsync();
            }

            TempData["CreateAdminAccount"] = "Admin Account Created Successfully";
            return RedirectToAction("AdminDashboard");
        }

        public async Task<IActionResult> UserAccess()
        {
            var ua = from adm in db.Admins
                     join rl in db.Roles
                     on adm.Roleid equals rl.Roleid
                     join st in db.Statuses
                     on adm.Status equals Convert.ToInt16(st.Id)
                     join acctype in db.Accounttypes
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
                Roles = db.Roles.ToList(),
            };

            return View(acc);
        }

        public async Task<IActionResult> EditUserAccess(int id)
        {
            var admin = await db.Admins.Where(x => x.Adminid == id).SingleOrDefaultAsync();
            var asp = await db.Aspnetusers.Where(x => x.Id == admin.Aspnetuserid).SingleOrDefaultAsync();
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

            List<int?> List = await db.Adminregions.Where(x => x.Adminid == admin.Adminid).Select(x => x.Regionid).ToListAsync();

            var acc = new Access()
            {
                EditAdminAccount = data,
                Roles = db.Roles.ToList(),
                Regions = db.Regions.ToList(),
                List = List,
            };

            return View(acc);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserAccess(Access data)
        {
            var admin = await db.Admins.Where(x => x.Adminid == data.EditAdminAccount.Adminid).SingleOrDefaultAsync();
            var asp = await db.Aspnetusers.Where(x => x.Id == data.EditAdminAccount.Aspnetuserid).SingleOrDefaultAsync();

            asp.Username = data.EditAdminAccount.UserName;
            asp.Modifieddate = DateTime.Now;
            asp.Email = data.EditAdminAccount.Email;

            db.Aspnetusers.Update(asp);
            await db.SaveChangesAsync();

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

            db.Admins.Update(admin);
            await db.SaveChangesAsync();

            if (data.EditAdminAccount.CheckBoxList != null)
            {
                List<int> List = data.EditAdminAccount.CheckBoxList.Split(", ").Select(int.Parse).ToList();

                db.Adminregions.RemoveRange(db.Adminregions.Where(z => z.Adminid == data.EditAdminAccount.Adminid));
                await db.SaveChangesAsync();

                foreach (int x in List)
                {
                    var ar = new Adminregion()
                    {
                        Regionid = x,
                        Adminid = admin.Adminid,
                    };

                    db.Adminregions.Update(ar);
                    await db.SaveChangesAsync();
                }
            }

            TempData["EditUserAccess"] = "User Access Edited Successfully";
            return RedirectToAction("UserAccess");
        }
    }
}
