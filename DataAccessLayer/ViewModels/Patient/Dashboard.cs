namespace DataAccessLayer.ViewModels.Patient
{
    public class Dashboard
    {
        public int Requestid { get; set; }
        public string? Firstname { get; set; }
        public int? Status { get; set; }
        public DateTime? Createddate { get; set; }
        public int? FileCount { get; set; }
        public string? Filename { get; set; }
    }
}
