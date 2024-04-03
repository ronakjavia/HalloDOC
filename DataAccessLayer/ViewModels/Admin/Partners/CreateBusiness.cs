using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Partners
{
    public class CreateBusiness
    {
        public int? Vendorid { get; set; }

        public string VendorName { get; set; }

        public int? Requestid { get; set; }

        public string? Faxnumber { get; set; }

        public string? Email { get; set; }

        public string? Businesscontact { get; set; }

        public string? Prescription { get; set; }

        public int? Noofrefill { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Createddate { get; set; }

        public string? Modifiedby { get; set; }

        public DateTime? Modifieddate { get; set; }

    }
}
