using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Partners
{
    public class Partners
    {
        public int Vendorid { get; set; }

        public string Profession { get; set; }

        public string BusinessName { get; set; }

        public string Email { get; set; }

        public string FaxNum { get; set; }

        public string PhoneNum { get; set; }

        public string BusinessContact { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Createddate { get; set; }

        public string? Modifiedby { get; set; }

        public DateTime? Modifieddate { get; set; }
    }
}
