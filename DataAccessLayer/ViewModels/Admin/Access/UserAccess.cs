using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Access
{
    public class UserAccess
    {
        public int AdminId { get; set; }

        public string AccountType { get; set; }

        public string AccountPOC { get; set; }  

        public string PhoneNumber { get; set; }

        public string Status {  get; set; }

        public int OpenReq {  get; set; }
    }
}
