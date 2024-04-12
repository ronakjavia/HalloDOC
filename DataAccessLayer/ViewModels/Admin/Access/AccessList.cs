using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Access
{
    public class AccessList
    {
        public int Roleid { get; set; }

        public string? Name { get; set; }

        public string AccName { get; set; }

        public DateTime Createddate { get; set; }

        public string? CheckBoxList { get; set; }

    }
}
