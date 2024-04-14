using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;
        private readonly EmailConfiguration _emailConfiguration;

        public LoginRepository(HalloDocDbContext halloDocDbContext, EmailConfiguration emailConfiguration)
        {
            _halloDocDbContext = halloDocDbContext;
            _emailConfiguration = emailConfiguration;
        }

        public async Task<bool> LoginPage(Aspnetuser user)
        {
            var _uname = await _halloDocDbContext.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefaultAsync();

            if (_uname != null)
            {
                var username = _uname.Username.ToString();
                //HttpContext.Session.SetString("UserName", username);
                var U = await _halloDocDbContext.Users.FirstOrDefaultAsync(m => m.Aspnetuserid == _uname.Id.ToString());
                //HttpContext.Session.SetString("UserID", U.Userid.ToString());
                //HttpContext.Session.SetString("role", username);

                if (username == "admin-rj")
                {
                    return true;
                }
                else
                {
                    return true;
                }
            }

            else
            {
                return false;
            }

        }

        public async Task<bool> ForgetPswd(Aspnetuser viewuser)
        {
            var user = await _halloDocDbContext.Aspnetusers.Where(x => x.Email == viewuser.Email).SingleOrDefaultAsync();

            if (user == null)
            {
                return true;
            }
            else
            {
                _emailConfiguration.SendMail("tatva.dotnet.ronakjavia@outlook.com", "sub", "body");
                return false;
            }

        }
    }
}
