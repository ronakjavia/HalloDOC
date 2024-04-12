using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.MyProfile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IAdminRepository
    {
        Task<CombineReq> AdminDashboard();
        Task<Main> MyProfile(int id);
        Task<bool> MyProfile(Main mpf);
        Task<bool> CreateReq();
        Task<bool> CreateReq(CreateReq data);
        Task<bool> SendLink(CombineReq cr);
        Task<bool> Logout();
    }
}
