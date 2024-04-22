using DataAccessLayer.Models;

namespace DataAccessLayer.ViewModels.Admin.Actions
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

        public int TotalFile { get; set; }

    }
}
