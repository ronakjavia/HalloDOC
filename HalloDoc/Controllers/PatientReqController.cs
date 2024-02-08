using System.Diagnostics;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers;

public class PatientReqController : Controller
{
    private readonly ILogger<PatientReqController> _logger;

    public PatientReqController(ILogger<PatientReqController> logger)
    {
        _logger = logger;
    }


    public IActionResult SubmitReqScreen()
    {
        return View("SubmitReqScreen", "_ReqLayout");
    }
    public IActionResult CreatePatientReq()
    {
        return View("CreatePatientReq", "_ReqLayout");
    }
    public IActionResult FriendReq()
    {
        return View("FriendReq", "_ReqLayout");
    }
    public IActionResult ConciergeReq()
    {
        return View("ConciergeReq", "_ReqLayout");
    }
    public IActionResult BusinessReq()
    {
        return View("BusinessReq", "_ReqLayout");
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
