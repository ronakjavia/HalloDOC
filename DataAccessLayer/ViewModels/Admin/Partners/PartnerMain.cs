using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Partners
{
    public class PartnerMain
    {
        public IEnumerable<Partners> Partners { get; set; }

        public CreateBusiness CreateBusiness { get; set; }

        public List<Region>? Region { get; set; }

        public List<Healthprofessionaltype> HealthProfessionType { get; set; }
    }
}
