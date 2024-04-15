using BusinessAccessLayer.Respository;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Provider
{
    public class ProviderActionsController : Controller
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IProviderActionsRepo _providerActionsRepo;

        public ProviderActionsController(HalloDocDbContext halloDocDbContext, IProviderActionsRepo providerActionsRepo)
        {
            _halloDocDbContext = halloDocDbContext;
            _providerActionsRepo = providerActionsRepo;
        }

        [HttpGet]
        public async Task<IActionResult> ViewCaseP(int id)
        {
            ViewCase viewCase = await _providerActionsRepo.ViewCaseP(id);

            return View(viewCase);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewCaseP(int id, ViewCase viewuser)
        {
            if (id != null)
            {
                await _providerActionsRepo.ViewCaseP(id, viewuser);

                TempData["ViewCase"] = "View Case Updated Successfully";
                return RedirectToAction("ViewCaseP", new { id = id });
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewNotesP(int id)
        {
            ViewNotes viewNotes = await _providerActionsRepo.ViewNotesP(id);
            return View(viewNotes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewNotesP(int id, ViewNotes data, int userid)
        {
            if (id != null)
            {
                await _providerActionsRepo.ViewNotesP(id, data, userid);

                TempData["ViewNotes"] = "View Notes Added Successfully";
                return RedirectToAction("ViewNotesP", new { id = id });
            }
            else
            {
                TempData["AdminNotes"] = "Physician Notes Updated Successfully";
                return RedirectToAction("ViewNotesP", "ProviderActions");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewUploadsP(int id)
        {
            ViewBag.ID = id;

            ViewUpload viewUpload = await _providerActionsRepo.ViewUploadsP(id);

            return View(viewUpload);
        }

        [HttpPost]
        public async Task<IActionResult> sendMailP(int id, string[] FileName)
        {
            if (id != null)
            {
                await _providerActionsRepo.sendMailP(id, FileName);

                TempData["MailSend"] = "Send Mail Successfully";
                return RedirectToAction("ViewUploadsP", new { id = id });
            }
            else
            {
                TempData["MailSendFailed"] = "Mail Could not be Send";
                return RedirectToAction("ViewUploadsP", new { id = id });
            }
        }

        public async Task<IActionResult> DeleteFileP(int id, string fileName)
        {
            if (id != null)
            {
                await _providerActionsRepo.DeleteFileP(id, fileName);

                TempData["DeleteFile"] = "File Deleted Successfully";
                return RedirectToAction("ViewUploadsP", new { id = id, });

            }
            else
            {
                TempData["DeleteFileFailed"] = "File Count not be Deleted";
                return RedirectToAction("ViewUploads", new { id = id, });
            }
        }

        [HttpGet]
        public async Task<IActionResult> OrdersP()
        {
            Orders orders = await _providerActionsRepo.OrdersP();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> OrderssP(string ProfessionType)
        {
            if (ProfessionType != null)
            {
                Orderdetail orderdetail = await _providerActionsRepo.OrderssP(ProfessionType);
                return Json(orderdetail);
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> OrdersssP(string vendorName)
        {
            if (vendorName != null)
            {
                Orders order = await _providerActionsRepo.OrdersssP(vendorName);
                return Json(order);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> OrdersP(int id, Orders data)
        {
            if (id != null)
            {
                await _providerActionsRepo.OrdersP(id, data);

                TempData["Order"] = "Order Data Added Successfully";
                return RedirectToAction("ProviderDash");
            }
            else
            {
                return View();
            }

        }

        [HttpPost]
        public async Task<IActionResult> SendAgreementCaseP(int id)
        {
            if (id != null)
            {
                await _providerActionsRepo.SendAgreementCaseP(id);

                TempData["MailSend"] = "Send Mail Successfully";
                return RedirectToAction("ViewUploadsP", new { id = id });
            }
            else
            {
                TempData["MailSendFailed"] = "Mail Could not be Send";
                return RedirectToAction("ViewUploadsP", new { id = id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> EncounterCaseP(int id)
        {
            EncounterCase encounterCase = await _providerActionsRepo.EncounterCaseP(id);
            return View(encounterCase);
        }

        [HttpPost]
        public async Task<IActionResult> EncounterCaseP(int id, EncounterCase data)
        {
            if (id != null)
            {
                await _providerActionsRepo.EncounterCaseP(id, data);

                TempData["Encounter"] = "Encounter Case Data Added Successfully";
                return RedirectToAction("ProviderDash");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProviderUploadP(IFormFile Filename, int Requestid)
        {
            if (Filename != null && Filename.Length > 0)
            {
                await _providerActionsRepo.ProviderUploadP(Filename, Requestid);

                TempData["FileUpload"] = "File Upload Successfully";
                return RedirectToAction("ViewUploadsP", new { id = Requestid });
            }
            else
            {
                return View();
            }
        }

        public async Task<IActionResult> TransferCaseP(int Id, string text, int Userid)
        {
            if (Id != null)
            {
                await _providerActionsRepo.TransferCaseP(Id, text, Userid);

                TempData["TransferCase"] = "Case Transfered Successfully";
                return RedirectToAction("ProviderDash");
            }
            else
            {
                TempData["TransferCaseFailed"] = "Case Transfering Failed";
                return View();
            }
        }

        public IActionResult DownloadFileP(string filename)
        {
            var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
            return PhysicalFile(path, "application/jpg", filename);
        }
    }
}
