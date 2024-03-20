using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin
{
    public class CloseCase
    {
        public int? Requestid { get; set; }
        public int Requestwisefileid { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DOB { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public List<Requestwisefile> requestwisefiles { get; set; }
    }
}
