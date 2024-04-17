using System.Diagnostics;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Patient;

public class PatientReqController : Controller
{
    private readonly HalloDocDbContext _halloDocDbContext;
    private readonly IPatientReqRepository _patientReqRepository;

    public PatientReqController(HalloDocDbContext halloDocDbContext, IPatientReqRepository patientReqRepository)
    {
        _halloDocDbContext = halloDocDbContext;
        _patientReqRepository = patientReqRepository;
    }

    public IActionResult SubmitReqScreen()
    {
        return View();
    }

    public async Task<IActionResult> CheckEmailAsync(string? email)
    {
        bool token = await _patientReqRepository.CheckEmailAsync(email);

        return Json(token);
    }

    public async Task<IActionResult> CreatePatientReq()
    {
        PatientReq patientReq = await _patientReqRepository.CreatePatientReq();
        
        return View(patientReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePatientReq(PatientReq viewuser)
    {
        if (viewuser != null)
        {
            await _patientReqRepository.CreatePatientReq(viewuser);

            TempData["SuccessReq"] = "Successfully Created Patient Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed to Create Patient Request";
            return RedirectToAction("CreatePatientReq");
        }
    }

    public async Task<IActionResult> FriendReq()
    {
        FamilyFriendReq familyFriendReq = await _patientReqRepository.FriendReq();
        
        return View(familyFriendReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FriendReq(FamilyFriendReq viewuser)
    {
        if (viewuser != null)
        {
            await _patientReqRepository.FriendReq(viewuser);

            TempData["SuccessReq"] = "Successfully Created Family/Friend Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed to Create Family/Friend Request";
            return RedirectToAction("CreatePatientReq");
        }
    }

    public async Task<IActionResult> ConciergeReq()
    {
        ConciergeReq conciergeReq = await _patientReqRepository.ConciergeReq();

        return View(conciergeReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConciergeReq(ConciergeReq viewuser)
    {
        if (viewuser != null)
        {
            await _patientReqRepository.ConciergeReq(viewuser);

            TempData["SuccessReq"] = "Successfully Created Concierge Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed Created Concierge Request";
            return View();
        }
    }

    public async Task<IActionResult> BusinessReq()
    {
        BusinessReq businessReq = await _patientReqRepository.BusinessReq();
        
        return View(businessReq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BusinessReq(BusinessReq viewuser)
    {
        if (viewuser != null)
        {
            await _patientReqRepository.BusinessReq(viewuser);

            TempData["SuccessReq"] = "Successfully Created Business Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed Created Business Request";
            return View();
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
