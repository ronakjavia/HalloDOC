using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Models;

namespace DataAccessLayer.ViewModels.Admin.Actions
{
    public class Orders
    {
        public int? Vendorid { get; set; }

        public string VendorName { get; set; }

        public int? Requestid { get; set; }

        public string? Faxnumber { get; set; }

        public string? Email { get; set; }

        public string? Businesscontact { get; set; }

        public string? Prescription { get; set; }

        public int? Noofrefill { get; set; }

        public DateTime? Createddate { get; set; }

        public List<Healthprofessional>? HealthProfession { get; set; }

        public List<Healthprofessionaltype> HealthProfessionType { get; set; }

        public List<string?> Vendors { get; set; }
    }
}
