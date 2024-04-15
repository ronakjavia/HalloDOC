using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IDashboardRepository
    {
        List<Dashboard> Dashboard(int Id);
        List<Dashboard> Document(int id);
        Task<PatientReq> Me(int id);
        Task<bool> Me(PatientReq viewuser);
        Task<PatientReq> SomeOneElse();
        Task<bool> SomeOneElse(PatientReq viewuser);
        Task<Profile> Profile();
        Task<bool> Profile(Profile viewuser);
        bool Upload(IFormFile Filename, int Requestid);

    }
}
