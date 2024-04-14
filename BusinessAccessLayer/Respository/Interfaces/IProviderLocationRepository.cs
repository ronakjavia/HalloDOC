using DataAccessLayer.ViewModels.Admin;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderLocationRepository
    {
        Task<ProviderLocation> ProviderLocation();
    }
}
