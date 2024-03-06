using DataAccessLayer.Models;
using System.Drawing;

namespace DataAccessLayer.ViewModels.Admin
{
    public class CombineReq
    {
        public List<Physician> Physicians { get; set; }

        public List<Casetag> CaseTags { get; set; }

        public IEnumerable<NewReq> New { get; set;}

        public IEnumerable<PendingReq> Pending { get; set;}

        public IEnumerable<ActiveReq> Active { get; set;}

        public IEnumerable<ConcludeReq> Conclude { get; set; }

        public IEnumerable<ToCloseReq> ToClose { get; set; }

        public IEnumerable<UnPaidReq> UnPaid { get; set; }
    }
}
