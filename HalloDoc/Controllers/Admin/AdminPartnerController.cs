using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Partners;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminPartnerController : Controller
    {
        private readonly HalloDocDbContext db;

        public AdminPartnerController(HalloDocDbContext db)
        {
            this.db = db;
        }

        public async Task<IActionResult> Partners()
        {
            var prtn = from hp in db.Healthprofessionals
                       join hpt in db.Healthprofessionaltypes
                       on hp.Profession equals hpt.Healthprofessionalid
                       where hp.Isdeleted != true
                       select new Partners()
                       {
                           Vendorid = hp.Vendorid,
                           BusinessName = hp.Vendorname,
                           Email = hp.Email,
                           PhoneNum = hp.Phonenumber,
                           BusinessContact = hp.Businesscontact,
                           FaxNum = hp.Faxnumber,
                           Profession = hpt.Professionname,
                       };

            var main = new PartnerMain();

            main.Partners = prtn;
            main.HealthProfessionType = db.Healthprofessionaltypes.ToList();

            return View(main);
        }

        [HttpGet]
        public async Task<IActionResult> Business()
        {
            var main = new PartnerMain();

            main.Region = await db.Regions.ToListAsync();
            main.HealthProfessionType = await db.Healthprofessionaltypes.ToListAsync();

            return View(main);
        }

        [HttpPost]
        public async Task<IActionResult> Business(PartnerMain pm)
        {
            if (!ModelState.IsValid)
            {
                var hp = new Healthprofessional();
                var hpCount = await db.Healthprofessionals.CountAsync();

                hp.Vendorid = hpCount + 1;
                hp.Vendorname = pm.CreateBusiness.BusinessName;
                hp.Profession = pm.CreateBusiness.Profession;
                hp.Email = pm.CreateBusiness.Email;
                hp.Createddate = DateTime.Now;
                hp.Faxnumber = pm.CreateBusiness.Faxnumber;
                hp.Phonenumber = pm.CreateBusiness.PhoneNumber;
                hp.Businesscontact = pm.CreateBusiness.Businesscontact;
                hp.Address = pm.CreateBusiness.Street + ", " + pm.CreateBusiness.City + " - " + pm.CreateBusiness.Zipcode + pm.CreateBusiness.Region;
                hp.City = pm.CreateBusiness.City;
                hp.State = pm.CreateBusiness.Region;
                hp.Zip = pm.CreateBusiness.Zipcode;


                db.Healthprofessionals.Add(hp);
                await db.SaveChangesAsync();

                TempData["Business"] = "New Business Data Added Successfully";
                return RedirectToAction("Partners");
            }
            else
            {
                TempData["BusinessFailed"] = "Adding New Business Failed";
                return BadRequest("Not Valid State");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditBusiness(int id)
        {
            var hp = await db.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();
            var pm = new PartnerMain();
            var cb = new CreateBusiness();

            cb.Vendorid = id;
            cb.BusinessName = hp.Vendorname;
            cb.PhoneNumber = hp.Phonenumber;
            cb.Email = hp.Email;
            cb.Faxnumber = hp.Faxnumber;
            cb.Businesscontact = hp.Businesscontact;
            cb.Profession = hp.Profession;
            cb.Street = hp.Address.Split(", ")[0];
            cb.City = hp.City;
            cb.Region = hp.State;
            cb.Zipcode = hp.Zip;
            pm.CreateBusiness = cb;
            pm.HealthProfessionType = db.Healthprofessionaltypes.ToList();
            pm.Region = db.Regions.ToList();

            return View(pm);
        }

        [HttpPost]
        public async Task<IActionResult> EditBusiness(PartnerMain pm)
        {
            var hp = await db.Healthprofessionals.Where(x => x.Vendorid == pm.CreateBusiness.Vendorid).SingleOrDefaultAsync();

            hp.Vendorname = pm.CreateBusiness.BusinessName;
            hp.Profession = pm.CreateBusiness.Profession;
            hp.Email = pm.CreateBusiness.Email;
            hp.Phonenumber = pm.CreateBusiness.PhoneNumber;
            hp.Faxnumber = pm.CreateBusiness.Faxnumber;
            hp.Businesscontact = pm.CreateBusiness.Businesscontact;
            hp.Address = pm.CreateBusiness.Street + ", " + pm.CreateBusiness.City + " - " + pm.CreateBusiness.Zipcode + ", " + pm.CreateBusiness.Region;
            hp.City = pm.CreateBusiness.City;
            hp.State = pm.CreateBusiness.Region;
            hp.Zip = pm.CreateBusiness.Zipcode;

            db.Healthprofessionals.Update(hp);
            await db.SaveChangesAsync();

            TempData["EditBusiness"] = "Business Data Edited Successfully";
            return RedirectToAction("EditBusiness", new { id = pm.CreateBusiness.Vendorid });
        }

        public async Task<IActionResult> DeleteBusiness(int id)
        {
            var hp = await db.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();

            hp.Isdeleted = true;

            db.Healthprofessionals.Update(hp);
            await db.SaveChangesAsync();

            TempData["DeleteBusiness"] = "Business Data Deleted Successfully";
            return RedirectToAction("Partners");
        }
    }
}
