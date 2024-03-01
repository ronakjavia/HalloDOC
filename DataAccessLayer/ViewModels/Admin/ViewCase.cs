namespace DataAccessLayer.ViewModels.Admin
{
    public class ViewCase
    {
        // RequestClient Data
        public int? Requestid { get; set; }

        public int? Requestclientid { get; set; }

        public string Notes { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public DateTime BirthDate { get; set; }

        public string Email { get; set; }

        public string? Phonenumber { get; set; }

        public int Status { get; set; }

        public string Address { get; set; }

        public string? RoomSite { get; set; }

        public string Region { get; set; }

        public decimal? latitude { get; set; }

        public decimal? longitude { get; set; }

        // Request Table
        public string? Requestor { get; set; }

        public int RequestTypeId { get; set; }
    }
}