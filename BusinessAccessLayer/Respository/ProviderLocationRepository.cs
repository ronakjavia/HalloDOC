using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository
{
    public class ProviderLocationRepository: IProviderLocationRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;

        public ProviderLocationRepository(HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
        }

        public async Task<ProviderLocation> ProviderLocation()
        {
            List<decimal?> LatList = await _halloDocDbContext.Physicianlocations.Select(x => x.Latitude).ToListAsync();
            List<decimal?> LngList = await _halloDocDbContext.Physicianlocations.Select(x => x.Longtitude).ToListAsync();
            List<string?> PhyName = await _halloDocDbContext.Physicianlocations.Select(x => x.Physicianname).ToListAsync();

            var pl = new ProviderLocation()
            {
                Latitude = string.Join(", ", LatList),
                Longitude = string.Join(", ", LngList),
                PhysicianName = string.Join(", ", PhyName),
            };
            return pl;
        }
    }
}
