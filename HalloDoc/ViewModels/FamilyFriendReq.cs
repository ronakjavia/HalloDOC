using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Models;

namespace HalloDoc.ViewModels
{
    public class FamilyFriendReq
    {
        [Column("requesttypeid")]
        public int Requesttypeid { get; set; }

        [Column("status")]
        public short Status { get; set; }

        [Column("createddate", TypeName = "timestamp without time zone")]
        public DateTime Createddate { get; set; }

        [Column("isurgentemailsent")]
        public bool Isurgentemailsent { get; set; }

        [Column("firstname")]
        [StringLength(100)]
        public string Firstname { get; set; } = null!;

        [Column("requestid")]
        public int Requestid { get; set; }

    }
}
