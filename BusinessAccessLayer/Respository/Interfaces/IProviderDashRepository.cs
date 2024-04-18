using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderDashRepository
    {
        Task<CombineReq> ProviderDash(int Id);
        Task<Main> MyProfileP(int id);
        Task<bool> MyProfileP(Main mpf);
        Task<CreateReq> CreateReqP();
        Task<bool> CreateReqP(CreateReq data);
        Task<bool> SendLinkP(CombineReq cr);

    }
}
