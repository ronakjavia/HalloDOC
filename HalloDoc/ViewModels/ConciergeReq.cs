using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Models;

namespace HalloDoc.ViewModels
{
    public class ConciergeReq
    {
        // Concierge Table
        [Column("conciergename")]
        [StringLength(100)]
        public string Conciergename { get; set; } = null!;

        [Column("street")]
        [StringLength(50)]
        public string Street { get; set; } = null!;

        [Column("city")]
        [StringLength(50)]
        public string City { get; set; } = null!;

        [Column("state")]
        [StringLength(50)]
        public string State { get; set; } = null!;

        [Column("zipcode")]
        [StringLength(50)]
        public string Zipcode { get; set; } = null!;

        [Column("createddate", TypeName = "timestamp without time zone")]
        public DateTime Createddate { get; set; }

        [Column("regionid")]
        public int? Regionid { get; set; }

        // Request Table
        [Column("userid")]
        public int? Userid { get; set; }

        [Column("requesttypeid")]
        public int Requesttypeid { get; set; }

        [Column("lastname")]
        [StringLength(100)]
        public string? Lastname { get; set; }

        [Column("email")]
        [StringLength(50)]
        public string? Email { get; set; }

        [Column("phonenumber")]
        [StringLength(23)]
        public string? Phonenumber { get; set; }

        [Column("status")]
        public short Status { get; set; }

        [Column("isurgentemailsent")]
        public bool Isurgentemailsent { get; set; }

        // RequestClient Table
        [Column("notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Column("firstname")]
        [StringLength(100)]
        public string Firstname { get; set; } = null!;

        [Column("lastname")]
        [StringLength(100)]
        public string? Lastname2 { get; set; }

        [Column("email")]
        [StringLength(50)]
        public string? Email2 { get; set; }

        [Column("phonenumber")]
        [StringLength(23)]
        public string? Phonenumber2 { get; set; }

        [Column("requestid")]
        public int Requestid { get; set; }
    }
}
