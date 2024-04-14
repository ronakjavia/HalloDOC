using BusinessAccessLayer.Respository.Interfaces;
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
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IPartnerRepository _partnerRepository;

        public AdminPartnerController(HalloDocDbContext halloDocDbContext, IPartnerRepository partnerRepository)
        {
            _halloDocDbContext = halloDocDbContext;
            _partnerRepository = partnerRepository;
        }

        public async Task<IActionResult> Partners()
        {
            PartnerMain partnerMain = await _partnerRepository.Partners();

            return View(partnerMain);
        }

        public async Task<IActionResult> Business()
        {
            PartnerMain partnerMain = await _partnerRepository.Business();

            return View(partnerMain);
        }

        [HttpPost]
        public async Task<IActionResult> Business(PartnerMain pm)
        {
            if (await _partnerRepository.Business(pm))
            {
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
            if (id != null)
            {
                PartnerMain partnerMain = await _partnerRepository.EditBusiness(id);
                return View(partnerMain);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditBusiness(PartnerMain pm)
        {
            TempData["EditBusiness"] = "Business Data Edited Successfully";
            return RedirectToAction("EditBusiness", new { id = pm.CreateBusiness.Vendorid });
        }

        public async Task<IActionResult> DeleteBusiness(int id)
        {
            if (await _partnerRepository.DeleteBusiness(id))
            {
                TempData["DeleteBusiness"] = "Business Data Deleted Successfully";
                return RedirectToAction("Partners");
            }
            else
            {
                TempData["DeleteBusinessFailed"] = "Deleting Business Data Failed";
                return RedirectToAction("Business");
            }
        }
    }
}
