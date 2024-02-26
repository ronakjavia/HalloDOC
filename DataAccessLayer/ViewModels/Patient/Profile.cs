using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.ViewModels.Patient
{
    public class Profile
    {
        // RequestClient Data
        [Column("requestid")]
        public int Requestid { get; set; }

        [Column("notes")]
        [StringLength(500)]
        public string Notes { get; set; }

        [Column("firstname")]
        [StringLength(100)]
        public string Firstname { get; set; } = null!;

        [Column("lastname")]
        [StringLength(100)]
        public string? Lastname { get; set; }

        [Column("email")]
        [StringLength(50)]
        public string? Email { get; set; }

        [Column("phonenumber")]
        [StringLength(23)]
        public string? Phonenumber { get; set; }

        [Column("street")]
        [StringLength(100)]
        public string? Street { get; set; }

        [Column("city")]
        [StringLength(100)]
        public string? City { get; set; }

        [Column("state")]
        [StringLength(100)]
        public string? State { get; set; }

        [Column("zipcode")]
        [StringLength(10)]
        public string? Zipcode { get; set; }


        // Request Table
        [Column("userid")]
        public int? Userid { get; set; }

        [Column("status")]
        public short Status { get; set; }

        // RequestWiseFile Data
        [Column("requestid")]
        public int Requestid2 { get; set; }

        [Column("filename")]
        [StringLength(500)]
        public string? Filename { get; set; }

        [Column("createddate", TypeName = "timestamp without time zone")]
        public DateTime Createddate { get; set; }

        public IFormFile? UploadFile { get; set; }

        public decimal? latitude { get; set; }

        public decimal? longitude { get; set; }
    }
}
