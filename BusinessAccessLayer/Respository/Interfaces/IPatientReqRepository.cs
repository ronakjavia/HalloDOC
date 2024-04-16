using DataAccessLayer.ViewModels.Patient;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Mvc;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IPatientReqRepository
    {
        Task<bool> CheckEmailAsync(string? email);
        Task<bool> CreatePatientReq(PatientReq viewuser);
        Task<bool> FriendReq(FamilyFriendReq viewuser);
        Task<bool> ConciergeReq(ConciergeReq viewuser);
        Task<bool> BusinessReq(BusinessReq viewuser);
        string UploadFile(IFormFile UploadFile, int Requestid);

    }
}
