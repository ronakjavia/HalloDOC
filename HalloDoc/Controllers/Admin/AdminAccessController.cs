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
            var ea = from role in db.Roles
                     select new AccessList
                     {
                         Roleid = role.Roleid,
                         Name = role.Name,
                         AccId = role.Accounttype,
                         Createddate = role.Createddate,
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

            return RedirectToAction("EditAccess", new { id = acc.CreateAccess.Roleid });
        }

        public async Task<IActionResult> DeleteAccess(int id)
        {
            db.Rolemenus.RemoveRange(db.Rolemenus.Where(z => z.Roleid == id));
            await db.SaveChangesAsync();

            db.Roles.RemoveRange(db.Roles.Where(z => z.Roleid == id));
            await db.SaveChangesAsync();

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

            return RedirectToAction("AdminDashboard");
        }


    }
}
