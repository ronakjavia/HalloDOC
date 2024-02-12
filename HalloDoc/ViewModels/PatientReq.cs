using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HalloDoc.ViewModels
{
    public class PatientReq
    {
        [Column("firstname")]
        [StringLength(100)]
        public string Firstname { get; set; } = null!;

        [Column("requestid")]
        public int Requestid { get; set; }
    }
}
