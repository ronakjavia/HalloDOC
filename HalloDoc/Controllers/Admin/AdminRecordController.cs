using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.Records;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Admin
{
    public class AdminRecordController : Controller
    {
        private readonly IRecordRepository _recordRepository;
        private readonly HalloDocDbContext _halloDocDbContext;

        public AdminRecordController(IRecordRepository recordRepository, HalloDocDbContext halloDocDbContext)
        {
            _recordRepository = recordRepository;
            _halloDocDbContext = halloDocDbContext;
        }

        public async Task<IActionResult> SearchRecords()
        {
            Records rec = await _recordRepository.SearchRecords();

            return View(rec);
        }

        public async Task<IActionResult> DeleteRecord(int id)
        {
            TempData["DeleteRecord"] = "Record Deleted Successfully";
            return RedirectToAction("SearchRecords");
        }

        public async Task<IActionResult> EmailLogs()
        {
            var rec = await _recordRepository.EmailLogs();

            return View(rec);
        }

        public async Task<IActionResult> SMSLogs()
        {
            return View();
        }

        public async Task<IActionResult> PatientHistory()
        {
            PatientHistory patientHistory = await _recordRepository.PatientHistory();

            return View(patientHistory);
        }

        public async Task<IActionResult> PatientRecords(int id)
        {
            PatientRecords patientRecords = await _recordRepository.PatientRecords(id);

            return View(patientRecords);
        }

        public async Task<IActionResult> BlockHistory()
        {
            Records records = await _recordRepository.BlockHistory();

            return View(records);
        }

        public async Task<IActionResult> UnBlock(int id)
        {
            TempData["UnBlock"] = "Record UnBlock Successfully";
            return RedirectToAction("BlockHistory");
        }

        public async Task<IActionResult> AdminViewCase(int id)
        {
            ViewCase viewCase = await _recordRepository.AdminViewCase(id);

            return View(viewCase);
        }

        public async Task<IActionResult> AdminViewUpload(int id)
        {
            ViewBag.ID = id;
            ViewUpload data = await _recordRepository.AdminViewUpload(id);

            return View(data);
        }
    }
}
