using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Access
{
    public class CreateAccess
    {
        public string? CheckBoxList { get; set; }

        public string? Name { get; set; }

        public short AccId { get; set; }

        public List<Accounttype> accountType {  get; set; }

        public List<Menu> menu {  get; set; }
    }
}
