using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;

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
        string UploadFile(IFormFile UploadFile, int Requestid);
        Task<Profile> Profile();
        Task<bool> Profile(Profile viewuser);
        bool Upload(IFormFile Filename, int Requestid);

    }
}
