using DataAccessLayer.ViewModels.Admin.MyProfile;
using DataAccessLayer.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderDashRepository
    {
        Task<CombineReq> ProviderDash(int Id);
        Task<Main> MyProfileP(int id);
        Task<bool> MyProfileP(Main mpf);
        Task<bool> CreateReqP(CreateReq data);
        Task<bool> SendLink(CombineReq cr);

    }
}
