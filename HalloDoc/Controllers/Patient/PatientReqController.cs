using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        var emailfind = await _halloDocDbContext.Aspnetusers.Where(x => x.Email == email).SingleOrDefaultAsync();
        bool token = emailfind != null;

        return Json(token);
    }

    public IActionResult CreatePatientReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePatientReq(PatientReq viewuser)
    {
        TempData["SuccessReq"] = "Successfully Created Patient Request";
        return RedirectToAction("SubmitReqScreen", "PatientReq");
    }

    public IActionResult FriendReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FriendReq(FamilyFriendReq viewuser)
    {
        TempData["SuccessReq"] = "Successfully Created Family/Friend Request";
        return RedirectToAction("SubmitReqScreen", "PatientReq");
    }

    public IActionResult ConciergeReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConciergeReq(ConciergeReq viewuser)
    {
        if (await _patientReqRepository.ConciergeReq(viewuser))
        {
            TempData["SuccessReq"] = "Successfully Created Concierge Request";
            return RedirectToAction("SubmitReqScreen", "PatientReq");
        }
        else
        {
            TempData["FailedReq"] = "Failed Created Concierge Request";
            return View();
        }
    }

    public IActionResult BusinessReq()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BusinessReq(BusinessReq viewuser)
    {
        if (await _patientReqRepository.BusinessReq(viewuser))
        {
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
