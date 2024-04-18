using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Http;
using System.Web.Mvc;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IProviderActionsRepo
    {
        Task<ViewCase> ViewCaseP(int id);

        Task<int> ViewCaseP(int id, ViewCase viewuser);

        Task<ViewNotes> ViewNotesP(int id);

        Task<bool> ViewNotesP(int id, ViewNotes data, int userid);

        Task<ViewUpload> ViewUploadsP(int id);

        Task<bool> sendMailP(int id, string[] FileName);

        Task<bool> DeleteFileP(int id, string fileName);

        Task<Orders> OrdersP();

        Task<Orders> OrderssP(string ProfessionType);

        Task<Orders> OrdersssP(string vendorName);

        Task<bool> OrdersP(int id, Orders data);

        Task<bool> SendAgreementCaseP(int id);

        Task<EncounterCase> EncounterCaseP(int id);

        Task<bool> EncounterCaseP(int id, EncounterCase data);

        Task<bool> IsFinalize(int id);

        Task<bool> ProviderUploadP(IFormFile Filename, int Requestid);

        Task<bool> TransferCaseP(int Id, string text, int Userid);

        Task<ViewUpload> ConcludeCareP(int id);

        Task<bool> AcceptP(int id, int Userid);

    }
}
