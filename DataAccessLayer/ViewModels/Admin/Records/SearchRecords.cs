using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Records
{
    public class SearchRecords
    {
        public int Requestid { get; set; }

        public int Requestclientid { get; set; }

        public string PatientName { get; set; }

        public string PhysicianName { get; set; }

        public string RequestType { get; set; }

        public DateTime DateOfService { get; set; }

        public string CloseCaseDAte { get; set; }

        public string Email {  get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public string ZipCode { get; set; }

        public string RequestStatus { get; set; }

        public string PhysicianNote { get; set; }

        public string CancelledByProviderNote { get; set; }

        public string AdminNote { get; set; }

        public string PatientNote { get; set; }

    }

}
