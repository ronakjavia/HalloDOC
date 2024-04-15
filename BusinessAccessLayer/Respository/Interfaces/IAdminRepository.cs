using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IAdminRepository
    {
        Task<CombineReq> AdminDashboard(int Id);
        Task<Main> MyProfile(int id);
        Task<bool> MyProfile(Main mpf);
        Task<bool> CreateReq(CreateReq data);
        Task<bool> SendLink(CombineReq cr);
    }
}
