using DataAccessLayer.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderLocationRepository
    {
        Task<ProviderLocation> ProviderLocation();
    }
}
