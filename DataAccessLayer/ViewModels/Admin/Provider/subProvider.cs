using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Admin.Provider
{
    public class subProvider
    {
        public int? Id { get; set; } = null!;

        public int? RoleId { get; set; }

        public int? StatusId { get; set; }

        public string? Firstname { get; set; }

        public string? Region { get; set; }

    }
}