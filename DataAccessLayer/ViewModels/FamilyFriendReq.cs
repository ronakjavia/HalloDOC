using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.ViewModels
{
    public class FamilyFriendReq
    {
        // Request Data
        [Column("requesttypeid")]
        public int Requesttypeid { get; set; }

        [Column("userid")]
        public int? Userid { get; set; }

        [Column("firstname")]
        [StringLength(100)]
        public string? Firstname { get; set; }

        [Column("lastname")]
        [StringLength(100)]
        public string? Lastname { get; set; }

        [Column("phonenumber")]
        [StringLength(23)]
        public string? Phonenumber { get; set; }

        [Column("email")]
        [StringLength(50)]
        public string? Email { get; set; }

        [Column("status")]
        public short Status { get; set; }

        [Column("createddate", TypeName = "timestamp without time zone")]
        public DateTime Createddate { get; set; }

        [Column("isurgentemailsent")]
        public bool Isurgentemailsent { get; set; }

        // RequestClient Data
        [Column("notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Column("firstname")]
        [StringLength(100)]
        public string Firstname2 { get; set; } = null!;

        [Column("lastname")]
        [StringLength(100)]
        public string? Lastname2 { get; set; }

        [Column("email")]
        [StringLength(50)]
        public string? Email2 { get; set; }

        [Column("phonenumber")]
        [StringLength(23)]
        public string? Phonenumber2 { get; set; }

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

        [Column("requestid")]
        public int Requestid { get; set; }

        [Column("requestid")]
        public int Requestid2 { get; set; }
        
        [Column("filename")]
        [StringLength(500)]
        public string? Filename { get; set; }

        [Column("createddate", TypeName = "timestamp without time zone")]
        public DateTime Createddate2 { get; set; }

        public IFormFile? UploadFile { get; set; }

    }
}
