using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.IO.Compression;

namespace HalloDoc.Controllers.Admin
{
    public class AdminActionsController : Controller
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IActionsRepo _actionsRepo;

        public AdminActionsController(HalloDocDbContext halloDocDbContext, IActionsRepo actionsRepo)
        {
            _halloDocDbContext = halloDocDbContext;
            _actionsRepo = actionsRepo;
        }

        [HttpGet]
        public async Task<IActionResult> ViewCase(int id)
        {
            ViewCase viewCase = await _actionsRepo.ViewCase(id);
            return View(viewCase);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewCase(int id, ViewCase viewuser)
        {
            if (id != null)
            {
                await _actionsRepo.ViewCase(id, viewuser);

                TempData["ViewCase"] = "View Case Updated Successfully";
                return RedirectToAction("ViewCase", new { id = id });
            }
            else
            {
                TempData["ViewCaseFailed"] = "Failed to Update View Case";
                return RedirectToAction("ViewCase", new { id = id });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewNotes(int id)
        {
            ViewNotes viewNotes = await _actionsRepo.ViewNotes(id);
            return View(viewNotes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ViewNotes(int id, ViewNotes data, int userid)
        {
            if (id != null)
            {
                await _actionsRepo.ViewNotes(id, data, userid);

                TempData["ViewNotes"] = "Admin Notes Added Successfully";
                return RedirectToAction("ViewNotes", new { id = id });
            }
            else
            {
                TempData["ViewNotesFailed"] = "Failed to Add Admin Notes";
                return RedirectToAction("ViewNotes", "Admin");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignCase(int id, string text, string region, int phy)
        {
            if (id != null)
            {
                await _actionsRepo.AssignCase(id, text, region, phy);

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
            if (id != null)
            {
                await _actionsRepo.CancelCase(id, text, select);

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
            if (id != null)
            {
                await _actionsRepo.BlockCase(id, text);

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

            ViewUpload viewUpload = await _actionsRepo.ViewUploads(id);

            return View(viewUpload);
        }

        [HttpPost]
        public async Task<IActionResult> sendMail(int id, string[] FileName)
        {
            if (FileName != null)
            {
                await _actionsRepo.sendMail(id, FileName);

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

            if (id != null)
            {
                await _actionsRepo.DeleteFile(id, fileName);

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
            Orders orders = await _actionsRepo.Orders();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Orderss(string ProfessionType)
        {
            if (ProfessionType != null)
            {
                Orders orders = await _actionsRepo.Orderss(ProfessionType);
                return Json(orders);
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
                Orders order = await _actionsRepo.Ordersss(vendorName);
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
            if (id != null)
            {
                await _actionsRepo.Orders(id, data);

                TempData["Order"] = "Order Data Added Successfully";
                return RedirectToAction("Orders");
            }
            else
            {
                TempData["OrderFailed"] = "Failed to Add Order Data";
                return RedirectToAction("Orders");
            }
        }

        [HttpPost]
        public async Task<IActionResult> TransferCase(int id, string text, string select1, string select2)
        {
            if (id != null)
            {
                await _actionsRepo.TransferCase(id, text, select1, select2);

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
            if (id != null)
            {
                await _actionsRepo.ClearCase(id);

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
                await _actionsRepo.SendAgreementCase(id);

                TempData["SendAgreement"] = "Agreement Send Successfully";
                return View();
            }
            else
            {
                TempData["SendAgreementFailed"] = "Failed to Send Agreement";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> EncounterCase(int id)
        {
            EncounterCase encounterCase = await _actionsRepo.EncounterCase(id);
            return View(encounterCase);
        }

        [HttpPost]
        public async Task<IActionResult> EncounterCase(int id, EncounterCase data)
        {
            if (id != null)
            {
                await _actionsRepo.EncounterCase(id, data);

                TempData["Encounter"] = "Encounter Case Data Added Successfully";
                return RedirectToAction("AdminDashboard");
            }
            else
            {
                TempData["EncounterFailed"] = "Failed to Add Encounter Case Data";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> CloseCase(int id)
        {
            CloseCase closeCase = await _actionsRepo.CloseCase(id);
            return View(closeCase);
        }

        [HttpPost]
        public async Task<IActionResult> CloseCase(int id, CloseCase data)
        {
            if (id != null)
            {
                await _actionsRepo.CloseCase(id, data);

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
            if (id != null)
            {
                await _actionsRepo.CloseTheCase(id);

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
                await _actionsRepo.AdminUpload(Filename, Requestid);

                TempData["FileUpload"] = "File Upload Successfully";
                return RedirectToAction("ViewUploads", new { id = Requestid });
            }
            else
            {
                TempData["FileUploadFailed"] = "File Upload Failed";
                return View();
            }

        }

        public IActionResult DownloadFile(string filename)
        {
            if (filename != null)
            {
                TempData["FileDownload"] = "File Download Successfully";

                var path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", "UploadFiles", filename);
                return PhysicalFile(path, "application/jpg", filename);
            }
            else
            {
                TempData["FileDownloadFailed"] = "File Download Failed";
                return View();
            }
        }

        public async Task<IActionResult> DownloadAllFiles(string checkBox, int userid)
        {
            if(checkBox != null) { 
                List<string> List = checkBox.Split(", ").ToList();

                var zipFileName = $"Documents_{DateTime.Now:yyyyMMddHHmmss}.zip";
                var zipFilePath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "DownloadableZips", zipFileName);

                var zipDirectory = Path.GetDirectoryName(zipFilePath);
                if (!Directory.Exists(zipDirectory))
                {
                    Directory.CreateDirectory(zipDirectory);
                }

                using (var zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    foreach (string x in List)
                    {
                        var documentPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Files", "UploadFiles", x);
                        zipArchive.CreateEntryFromFile(documentPath, x);
                    }
                }

                var zipFileBytes = await System.IO.File.ReadAllBytesAsync(zipFilePath);

                TempData["ZipDownload"] = "Zip Download Successfully";
                return File(zipFileBytes, "application/zip", zipFileName);
            }
            else
            {
                TempData["ZipDownloadFailed"] = "Zip Download Failed";
                return BadRequest("Error downloading files");
            }
        }
    }
}
