using AspNetCore;
using BusinessAccessLayer.Respository;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers.Admin
{
    public class ProviderLocationController : Controller
    {
        private readonly IProviderLocationRepository _providerLocationRepository;

        public ProviderLocationController(IProviderLocationRepository providerLocationRepository)
        {
            _providerLocationRepository = providerLocationRepository;
        }

        public async Task<ProviderLocation> ProviderLocation()
        {
            ProviderLocation pl = new ProviderLocation();

            return pl;
        }
    }
}
