using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IAccessRepository
    {
        Task<Access> Access();
        Task<Access> CreateAccess();
        List<Menu> CreateAccessList(int accountType);
        Task<bool> CreateAccess(string checkBox, short accId, string name, int userid);
        Task<Access> EditAccess(int id);
        Task<bool> EditAccess(Access acc);
        Task<bool> DeleteAccess(int id);
        Task<Access> AdminAccount();
        Task<bool> AdminAccount(AdminAccount data);
        Task<Access> UserAccess();
        Task<Access> EditUserAccess(int id);
        Task<bool> EditUserAccess(Access data);
    }
}
