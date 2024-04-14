using DataAccessLayer.Models;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface ILoginRepository
    {
        Task<bool> LoginPage(Aspnetuser user);
        Task<bool> ForgetPswd(Aspnetuser viewuser);
    }
}
