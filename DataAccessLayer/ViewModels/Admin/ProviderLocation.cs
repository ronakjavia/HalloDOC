using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin
{
    public class ProviderLocation
    {
        public int? PhysicianId { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string PhysicianName { get; set; }

        public string Address { get; set; } 

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
    }
}
