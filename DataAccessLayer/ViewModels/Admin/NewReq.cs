using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin
{
    public class NewReq
    {
        // RequestClient Data
        public int? Requestid { get; set; }

        public int? Requestclientid { get; set; }

        public string Notes { get; set; }

        public string Fullname { get; set; }
        
        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public string? Phonenumber { get; set; }

        public string DOB { get; set; }

        public string? Address { get; set; }

        public string Email { get; set; }


        // Request Table
        public string? Requestor { get; set; }

        public DateTime? RequesterDate { get; set; }

        public int Status { get; set; }

        public string? MobileRequestor { get; set; }

        // Requesttype Table
        public int? RequestTypeId { get; set; }

        // CaseTag Table
        public string? Name { get; set; }

    }
}
