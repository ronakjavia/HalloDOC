using DataAccessLayer.Models;

namespace DataAccessLayer.ViewModels.Admin.Provider
{
    public class Providers
    {
        public List<Region> Regions { get; set; }

        public IEnumerable<subProvider> subProvider { get; set; }

    }
}
