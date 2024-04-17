using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IPatientReqRepository
    {
        Task<bool> CheckEmailAsync(string? email);
        Task<PatientReq> CreatePatientReq();
        Task<bool> CreatePatientReq(PatientReq viewuser);
        Task<FamilyFriendReq> FriendReq();
        Task<bool> FriendReq(FamilyFriendReq viewuser);
        Task<ConciergeReq> ConciergeReq();
        Task<bool> ConciergeReq(ConciergeReq viewuser);
        Task<BusinessReq> BusinessReq();
        Task<bool> BusinessReq(BusinessReq viewuser);
        string UploadFile(IFormFile UploadFile, int Requestid);

    }
}
