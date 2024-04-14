using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Admin.Provider;
using DataAccessLayer.ViewModels.Admin.Scheduling;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Admin
{
    [CheckAccess("admin-rj")]

    public class AdminProviderController : Controller
    {
        private readonly IProviderRepository _providerRepository;

        public AdminProviderController(IProviderRepository providerRepository)
        {
            _providerRepository = providerRepository;
        }

        public async Task<IActionResult> Provider()
        {
            Providers providers = await _providerRepository.Provider();

            return View(providers);
        }

        [HttpPost]
        public async Task<IActionResult> Providers(int id)
        {
            TempData["Provider"] = "Notification Stopped Successfully";
            return RedirectToAction("Provider", new { id = id });
        }

        [HttpPost]
        public async Task<IActionResult> ContactProvider(string msg, int id)
        {
            TempData["MailSend"] = "Mail Send Successfully";
            return RedirectToAction("Provider");
        }

        public async Task<IActionResult> EditProvider(int id)
        {
            Providers providers = await _providerRepository.EditProvider(id);
            return View(providers);
        }

        [HttpPost]
        public async Task<IActionResult> EditProvider(Providers data)
        {
            if (await _providerRepository.EditProvider(data))
            {
                TempData["EditProvider"] = "Provider Data Edited Successfully";
                return RedirectToAction("EditProvider", new { id = data.CProvider.Physicianid });
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletePhysician(int id)
        {
            TempData["DeleteProvider"] = "Provider Deleted Successfully";
            return RedirectToAction("Provider");
        }

        public async Task<IActionResult> CreateProvider(int aspid)
        {
            Providers providers = await _providerRepository.CreateProvider(aspid);
            return View(providers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProvider(Providers data)
        {
            if (await _providerRepository.CreateProvider(data))
            {
                TempData["CreateProvider"] = "Provider Created Successfully";
                return RedirectToAction("Provider");
            }
            else
            {
                TempData["CreateProviderFailed"] = "Failed to Create Provider";
                return RedirectToAction("CreateProvider", new { aspid = data.CProvider.Aspnetuserid });
            }
        }

        public async Task<IActionResult> Scheduling()
        {
            Scheduling scheduling = await _providerRepository.Scheduling();
            return View(scheduling);
        }

        public async Task<IActionResult> Day()
        {
            Scheduling scheduling = await _providerRepository.Scheduling();
            return PartialView("/Views/AdminProvider/_Day.cshtml", scheduling);
        }

        public async Task<IActionResult> Week()
        {
            Scheduling scheduling = await _providerRepository.Scheduling();

            return PartialView("/Views/AdminProvider/_Week.cshtml", scheduling);
        }

        public async Task<IActionResult> Month()
        {
            return PartialView("/Views/AdminProvider/_Month.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> CreateShift(Scheduling sch)
        {
            TempData["CreateShift"] = "Shift Created Successfully";
            return RedirectToAction("Scheduling");
        }

        public async Task<IActionResult> PhysicianUpload(IFormFile Filename, int Physicianid)
        {
            if (await _providerRepository.PhysicianUpload(Filename, Physicianid))
            {
                TempData["FileUpload"] = "File Upload Successfully";
                return Ok();
            }

            TempData["FileUploadFailed"] = "File Uploading Failed";
            return BadRequest("Failed");
        }

        public async Task<IActionResult> OnBoardingUpload(IFormFile Filename, int Physicianid, int OnBoard)
        {
            if (await _providerRepository.OnBoardingUpload(Filename, Physicianid, OnBoard))
            {
                TempData["FileUpload"] = "File Upload Successfully";
                return Ok();
            }

            TempData["FileUploadFailed"] = "File Uploading Failed";
            return BadRequest("Failed");
        }

        public async Task<IActionResult> ViewDoc(int OnBoard, int Physicianid)
        {
            var FilePath = await _providerRepository.ViewDoc(OnBoard, Physicianid);

            if (FilePath != null)
            {
                return Json(FilePath);
            }
            else
            {
                return View();
            }
        }

    }
}
