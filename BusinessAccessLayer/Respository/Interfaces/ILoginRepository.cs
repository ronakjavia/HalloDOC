using DataAccessLayer.Models;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface ILoginRepository
    {
        Task<string> LoginPage(Aspnetuser user, int Id);
        Task<Aspnetuser> ForgetPswd(Aspnetuser viewuser);
    }
}
