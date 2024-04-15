using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Web.Helpers;

namespace HalloDoc.Controllers.Admin
{
    public class ProviderActionsController : Controller
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IActionsRepo _actionsRepository;

        public ProviderActionsController(HalloDocDbContext halloDocDbContext, IActionsRepo actionsRepository)
        {
            _halloDocDbContext = halloDocDbContext;
            _actionsRepository = actionsRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ViewCase(int id)
        {
            ViewCase viewCase = await _actionsRepository.ViewCase(id);

            return View(viewCase);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewCase(int id, ViewCase viewuser)
        {
            if (id != null)
            {
                TempData["ViewCase"] = "View Case Updated Successfully";
                return RedirectToAction("ViewCase", new { id = id });
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewNotes(int id)
        {
            ViewNotes viewNotes = await _actionsRepository.ViewNotes(id);
            return View(viewNotes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewNotes(int id, ViewNotes data)
        {

            if (await _actionsRepository.ViewNotes(id, data))
            {
                TempData["ViewNotes"] = "View Notes Added Successfully";
                return RedirectToAction("ViewNotes", new { id = id });
            }
            else
            {
                TempData["AdminNotes"] = "Admin Notes Updated Successfully";
                return RedirectToAction("ViewNotes", "Admin");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignCase(int id, string text, string region, int phy)
        {
            if (await _actionsRepository.AssignCase(id, text, region, phy))
            {
                TempData["AssignCase"] = "Case Assign Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["AssignCaseFailed"] = "Case Assigning Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelCase(int id, string text, string select)
        {
            if (await _actionsRepository.CancelCase(id, text, select))
            {
                TempData["CancelCase"] = "Case Cancelled Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["CancelCaseFailed"] = "Cancel Case Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BlockCase(int id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BlockCase(int id, string text)
        {
            if (await _actionsRepository.BlockCase(id, text))
            {
                TempData["BlockCase"] = "Blocked Case Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["BlockCaseFailed"] = "Block Case Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewUploads(int id)
        {
            ViewBag.ID = id;

            ViewUpload viewUpload = await _actionsRepository.ViewUploads(id);

            return View(viewUpload);
        }

        [HttpPost]
        public async Task<IActionResult> sendMail(int id, string[] FileName)
        {
            if (await _actionsRepository.sendMail(id, FileName))
            {
                TempData["MailSend"] = "Send Mail Successfully";
                return RedirectToAction("ViewUploads", new { id = id });
            }
            else
            {
                TempData["MailSendFailed"] = "Mail Could not be Send";
                return RedirectToAction("ViewUploads", new { id = id });
            }
        }

        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {

            if (await _actionsRepository.DeleteFile(id, fileName))
            {
                TempData["DeleteFile"] = "File Deleted Successfully";
                return RedirectToAction("ViewUploads", new { id = id, });

            }
            else
            {
                TempData["DeleteFileFailed"] = "File Count not be Deleted";
                return RedirectToAction("ViewUploads", new { id = id, });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            Orders orders = await _actionsRepository.Orders();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Orderss(string ProfessionType)
        {
            if (ProfessionType != null)
            {
                Orderdetail orderdetail = await _actionsRepository.Orderss(ProfessionType);
                return Json(orderdetail);
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Ordersss(string vendorName)
        {
            if (vendorName != null)
            {
                Orders order = await _actionsRepository.Ordersss(vendorName);
                return Json(order);
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Orders(int id, Orders data)
        {
            if (await _actionsRepository.Orders(id, data))
            {
                TempData["Order"] = "Order Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                return View();
            }

        }

        [HttpPost]
        public async Task<IActionResult> TransferCase(int id, string text, string select1, string select2)
        {
            if (await _actionsRepository.TransferCase(id, text, select1, select2))
            {
                TempData["Transfer"] = "Transfer Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["TransferFailed"] = "Transfer Case Data Adding Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ClearCase(int id)
        {
            if (await _actionsRepository.ClearCase(id))
            {
                TempData["ClearCase"] = "Clear Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["ClearCaseFailed"] = "Clear Case Data Adding Failed";
                return RedirectToAction("AdminDashboard");
            }
        }

        public async Task<IActionResult> SendAgreementCase(int id)
        {
            if (id != null)
            {
                await _actionsRepository.SendAgreementCase(id);

                return View();
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> EncounterCase(int id)
        {
            EncounterCase encounterCase = await _actionsRepository.EncounterCase(id);
            return View(encounterCase);
        }

        [HttpPost]
        public async Task<IActionResult> EncounterCase(int id, EncounterCase data)
        {
            if (await _actionsRepository.EncounterCase(id, data))
            {
                TempData["Encounter"] = "Encounter Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> CloseCase(int id)
        {
            CloseCase closeCase = await _actionsRepository.CloseCase(id);
            return View(closeCase);
        }

        [HttpPost]
        public async Task<IActionResult> CloseCase(int id, CloseCase data)
        {
            if (await _actionsRepository.CloseCase(id, data))
            {
                TempData["CloseCase"] = "Close Case Updated Successfully";
                return RedirectToAction("CloseCase", new { id = id });
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CloseTheCase(int id)
        {
            if (await _actionsRepository.CloseTheCase(id))
            {
                TempData["CloseTheCase"] = "Case Closed Successfully";
                return RedirectToAction("CloseCase", new { id = id });
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminUpload(IFormFile Filename, int Requestid)
        {
            if (Filename != null && Filename.Length > 0)
            {
                TempData["FileUpload"] = "File Upload Successfully";
                return RedirectToAction("ViewUploads", new { id = Requestid });
            }
            else
            {
                return View();
            }

        }

        public IActionResult DownloadFile(string filename)
        {
            var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", filename);
            return PhysicalFile(path, "application/jpg", filename);
        }
    }
}
