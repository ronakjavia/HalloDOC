using DataAccessLayer.ViewModels.Admin.Provider;
using DataAccessLayer.ViewModels.Admin.Scheduling;
using Microsoft.AspNetCore.Http;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderRepository
    {
        Task<Providers> Provider();
        Task<bool> Providers(int id);
        Task<bool> ContactProvider(string msg, int id);
        Task<Providers> EditProvider(int id);
        Task<bool> EditProvider(Providers data);
        Task<bool> DeletePhysician(int id);
        Task<Providers> CreateProvider(int aspid);
        Task<bool> CreateProvider(Providers data);
        Task<Scheduling> Scheduling();
        Task<bool> Day();
        Task<bool> Week();
        Task<bool> CreateShift(Scheduling sch);
        Task<bool> PhysicianUpload(IFormFile Filename, int Physicianid);
        Task<bool> OnBoardingUpload(IFormFile Filename, int Physicianid, int OnBoard);
        Task<string> ViewDoc(int OnBoard, int Physicianid);

    }
}
