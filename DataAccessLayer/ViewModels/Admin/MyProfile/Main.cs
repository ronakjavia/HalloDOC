using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.MyProfile
{
    public class Main
    {
        public List<Region?> Regions { get; set; }

        public List<Role?> Roles { get; set; }

        public MyProfile Profile { get; set; }

        public List<int?> List { get; set; } = null;

    }
}
