using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Records
{
    public class EmailLogs
    {
        public string Recipient { get; set; }

        public string? RoleName { get; set; }

        public int? Action { get; set; }

        public string Email { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? SentDate { get; set; }

        public bool? Sent {  get; set; }

        public int? SentTry {  get; set; }

        public string ConfirmationNumber { get; set; }
    }
}
