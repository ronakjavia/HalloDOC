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
        public List<int?> List { get; set; }

        public List<Region?> Regions { get; set; }

        public List<Role?> Roles { get; set; }

        public MyProfile Profile { get; set; }

    }
}
