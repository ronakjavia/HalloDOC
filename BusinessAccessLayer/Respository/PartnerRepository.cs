using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Partners;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class PartnerRepository:IPartnerRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;

        public PartnerRepository(HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
        }

        public async Task<PartnerMain> Partners()
        {
            var prtn = from hp in _halloDocDbContext.Healthprofessionals
                       join hpt in _halloDocDbContext.Healthprofessionaltypes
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

            var partnerMain = new PartnerMain();

            partnerMain.Partners = prtn;
            partnerMain.HealthProfessionType = _halloDocDbContext.Healthprofessionaltypes.ToList();

            return partnerMain;
        }

        public async Task<PartnerMain> Business()
        {
            var main = new PartnerMain();

            main.Region = await _halloDocDbContext.Regions.ToListAsync();
            main.HealthProfessionType = await _halloDocDbContext.Healthprofessionaltypes.ToListAsync();

            return main;
        }

        public async Task<bool> Business(PartnerMain pm)
        {
            if (pm!= null)
            {
                var hp = new Healthprofessional();
                var hpCount = await _halloDocDbContext.Healthprofessionals.CountAsync();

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


                _halloDocDbContext.Healthprofessionals.Add(hp);
                await _halloDocDbContext.SaveChangesAsync();

                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<PartnerMain> EditBusiness(int id)
        {
            var hp = await _halloDocDbContext.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();
            var pm = new PartnerMain();
            var cb = new CreateBusiness();

            cb.Vendorid = id;
            cb.BusinessName = hp.Vendorname;
            cb.PhoneNumber = hp.Phonenumber;
            cb.Email = hp.Email;
            cb.Faxnumber = hp.Faxnumber;
            cb.Businesscontact = hp.Businesscontact;
            cb.Profession = hp.Profession;
            cb.Street = (hp.Address != null)?hp.Address.Split(", ")[0]:"";
            cb.City = hp.City;
            cb.Region = hp.State;
            cb.Zipcode = hp.Zip;
            pm.CreateBusiness = cb;
            pm.HealthProfessionType = _halloDocDbContext.Healthprofessionaltypes.ToList();
            pm.Region = _halloDocDbContext.Regions.ToList();

            return pm;
        }

        public async Task<bool> EditBusiness(PartnerMain pm)
        {
            var hp = await _halloDocDbContext.Healthprofessionals.Where(x => x.Vendorid == pm.CreateBusiness.Vendorid).SingleOrDefaultAsync();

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

            _halloDocDbContext.Healthprofessionals.Update(hp);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteBusiness(int id)
        {
            var hp = await _halloDocDbContext.Healthprofessionals.Where(x => x.Vendorid == id).SingleOrDefaultAsync();

            hp.Isdeleted = true;

            _halloDocDbContext.Healthprofessionals.Update(hp);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }
    }
}
