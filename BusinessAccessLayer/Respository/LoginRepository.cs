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

        public async Task<string> LoginPage(Aspnetuser user, int Id)
        {
            var _uname = await _halloDocDbContext.Aspnetusers.Where(x => x.Username == user.Username && x.Passwordhash == user.Passwordhash).FirstOrDefaultAsync();
            var User = await _halloDocDbContext.Users.Where(m => m.Aspnetuserid == _uname.Id.ToString()).FirstOrDefaultAsync();

            var str = _uname.Username + ", " + _uname.Id + "," + User.Userid;

            if (_uname != null)
            {
                return str;
            }
            else
            {
                return null;
            }

        }

        public async Task<Aspnetuser> ForgetPswd(Aspnetuser viewuser)
        {
            var user = await _halloDocDbContext.Aspnetusers.Where(x => x.Email == viewuser.Email).SingleOrDefaultAsync();

            if (user != null)
            {
                return user;
            }
            else
            {
                return null;
            }

        }
    }
}
