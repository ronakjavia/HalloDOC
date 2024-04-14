namespace DataAccessLayer.ViewModels.Patient
{
    public class Dashboard
    {
        public int UserId { get; set; }
        public int Requestid { get; set; }
        public string? Firstname { get; set; }
        public int? Status { get; set; }
        public string? Createddate { get; set; }
        public int? FileCount { get; set; }
        public string? Filename { get; set; }
    }
}
