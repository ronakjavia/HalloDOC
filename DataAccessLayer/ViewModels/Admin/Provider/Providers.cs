using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Scheduling;

namespace DataAccessLayer.ViewModels.Admin.Provider
{
    public class Providers
    {
        public List<Region?> Regions { get; set; }

        public List<Physicianregion?> PhyRegions { get; set; }

        public List<Role?> Roles { get; set; }

        public List<int?> List { get; set; }

        public List<int> IsNoti { get; set; }

        public IEnumerable<subProvider> subProvider { get; set; }

        public CreateProvider CProvider { get; set; }

    }
}
