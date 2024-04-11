using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Records
{
    public class PatientRecords
    {
        public int Requestid { get; set; }

        public string Requesttype { get; set; }

        public string? Firstname { get; set; }

        public string? Lastname { get; set; }

        public string? Phonenumber { get; set; }

        public string? Email { get; set; }

        public string Status { get; set; }

        public string Physician { get; set; }

        public string? Confirmationnumber { get; set; }
        
        public DateTime Createddate { get; set; }

        public int FileCount { get; set; }
    }
}
