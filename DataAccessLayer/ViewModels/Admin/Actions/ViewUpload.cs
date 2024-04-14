using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Actions
{
    public class ViewUpload
    {
        public int Requestid { get; set; }
        public int Requestwisefileid { get; set; }
        public int? Userid { get; set; }
        public DateTime? Createddate { get; set; }
        public string? Filename { get; set; }
        public string? Firstname { get; set; }
        public List<Requestwisefile> requestwisefiles { get; set; }

        public static implicit operator ViewUpload(ViewNotes v)
        {
            throw new NotImplementedException();
        }
    }
}
