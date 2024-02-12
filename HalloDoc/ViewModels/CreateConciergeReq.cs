using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Models;

namespace HalloDoc.ViewModels
{
    public class CreateConciergeReq
    {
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

        [Column("firstname")]
        [StringLength(100)]
        public string Firstname { get; set; } = null!;

        [Column("requestid")]
        public int Requestid { get; set; }
    }
}
