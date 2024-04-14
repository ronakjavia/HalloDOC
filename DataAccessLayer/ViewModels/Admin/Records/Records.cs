using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Records
{
    public class Records
    {
        public List<Status> Status { get; set; }

        public List<Role> Roles { get; set; }

        public List<Requesttype> Requesttype { get; set; }

        public IEnumerable<SearchRecords> SearchRecord { get; set; }

        public IEnumerable<EmailLogs> EmailLogs { get; set; }

        public IEnumerable<BlockHistory> BlockHistory { get; set; }
        
        public IEnumerable<PatientHistory> PatientHistory { get; set; }
        
        public IEnumerable<PatientRecords> PatientRecords { get; set; }

    }
}
