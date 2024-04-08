using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Scheduling
{
    public class CreateShift
    {
        public int Shiftid { get; set; }

        public int Physicianid { get; set; }

        public int RegionId { get; set; }
                
        public DateOnly ShiftDate { get; set; }

        public TimeOnly StartTime { get; set; }
        
        public TimeOnly EndTime { get; set; }
        
        public bool IsRepeat { get; set; }

        public string Weekdays { get; set; }

        public int RepeatUpto { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }
}
