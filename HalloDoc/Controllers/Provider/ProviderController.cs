using BusinessAccessLayer.Respository;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HalloDoc.Controllers.Provider
{
    [CheckAccess("Physician1")]
    public class ProviderController : Controller
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly IProviderDashRepository _providerDashRepository;

        public ProviderController(HalloDocDbContext halloDocDbContext, IProviderDashRepository providerDashRepository)
        {
            _halloDocDbContext = halloDocDbContext;
            _providerDashRepository = providerDashRepository;
        }

        public async Task<IActionResult> ProviderDash(int Id)
        {
            ViewBag.New = await (from ReqClient in _halloDocDbContext.Requestclients
                                 join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                 where Req.Status == 2 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null && Req.Accepteddate == null
                                 select Req).CountAsync();

            ViewBag.Pending = await (from ReqClient in _halloDocDbContext.Requestclients
                                     join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                     join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                     where Req.Status == 2 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null && Req.Accepteddate != null
                                     select Req).CountAsync();

            ViewBag.Active = await (from ReqClient in _halloDocDbContext.Requestclients
                                    join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                    join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                    where Req.Status == 3 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null
                                    select Req).CountAsync();

            ViewBag.Conclude = await (from ReqClient in _halloDocDbContext.Requestclients
                                      join Req in _halloDocDbContext.Requests on ReqClient.Requestid equals Req.Requestid
                                      join phy in _halloDocDbContext.Physicians on Req.Physicianid equals phy.Physicianid
                                      where Req.Status == 4 && Req.Isdeleted != true && Req.Userid == Id && Req.Physicianid != null
                                      select Req).CountAsync();

            CombineReq combineReq = await _providerDashRepository.ProviderDash(Id);

            return View(combineReq);
        }

        [HttpGet]
        public async Task<IActionResult> MyProfileP(int id)
        {
            Main main = await _providerDashRepository.MyProfileP(id);
            return View(main);
        }

        [HttpPost]
        public async Task<IActionResult> MyProfileP(Main mpf)
        {
            if (await _providerDashRepository.MyProfileP(mpf))
            {
                TempData["MyProfile"] = "MyProfile Updated Successfully";
                return RedirectToAction("MyProfileP", new { id = mpf.Profile.Aspnetuserid });
            }
            else
            {
                return View();
            }
        }

        public async Task<IActionResult> CreateReqP()
        {
            CreateReq createReq = await _providerDashRepository.CreateReqP();

            return View(createReq);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReqP(CreateReq data)
        {
            if (data != null)
            {
                await _providerDashRepository.CreateReqP(data);

                TempData["CreateReq"] = "Request Created Successfully";
                return RedirectToAction("ProviderDash", new {id = data.Userid});
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendLinkP(CombineReq cr)
        {
            if (cr != null)
            {
                await _providerDashRepository.SendLinkP(cr);

                TempData["SendLink"] = "Mail Send to Patient for Submitting Request";
                return RedirectToAction("ProviderDash", new { id = cr.SendLink.Userid });
            }
            else
            {
                return View();
            }
        }

        public IActionResult Logout()
        {
            TempData["LogoutSuccess"] = "Logout Successfully";

            HttpContext.Session.Clear();
            return RedirectToAction("LoginPage", "Login");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
