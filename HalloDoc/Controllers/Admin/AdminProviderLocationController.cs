using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Admin
{
    public class AdminProviderLocationController : Controller
    {
        private readonly IProviderLocationRepository _providerLocationRepository;

        public AdminProviderLocationController(IProviderLocationRepository providerLocationRepository)
        {
            _providerLocationRepository = providerLocationRepository;
        }

        public async Task<IActionResult> ProviderLocation()
        {
            ProviderLocation providerLocation = await _providerLocationRepository.ProviderLocation();

            return View(providerLocation);
        }
    }
}
