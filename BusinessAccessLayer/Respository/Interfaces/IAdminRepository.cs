using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IAdminRepository
    {
        Task<CombineReq> _Newww(int page = 1, int pageSize = 3);
        Task<CombineReq> AdminDashboard();
        Task<Main> MyProfile(int id);
        Task<bool> MyProfile(Main mpf);
        Task<bool> CreateReq(CreateReq data);
        Task<bool> SendLink(CombineReq cr);
    }
}
