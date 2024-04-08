using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Access
{
    public class Access
    {
        public List<Accounttype?> accountType { get; set; }

        public List<Menu?> menu { get; set; }

        public List<Region?> Regions { get; set; }

        public List<Role?> Roles { get; set; }

        public List<int?> List { get; set; }

        public AdminAccount AdminAccount { get; set; }

        public EditAdminAccount EditAdminAccount { get; set; }

        public CreateAccess CreateAccess { get; set; }
        
        public IEnumerable<AccessList> AccessList { get; set; }

        public IEnumerable<UserAccess> UserAccess { get; set; }
    }
}
