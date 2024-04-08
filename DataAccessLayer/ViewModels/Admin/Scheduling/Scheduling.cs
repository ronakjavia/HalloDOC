using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Scheduling
{
    public class Scheduling
    {
        public List<Physician> Physicians { get; set; }

        public List<Region> Regions { get; set; }

        public CreateShift CreateShift { get; set; }

        public IEnumerable<Day> Day { get; set; }

    }
}
