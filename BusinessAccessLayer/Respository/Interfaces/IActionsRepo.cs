using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IActionsRepo
    {
        Task<ViewCase> ViewCase(int id);

        Task<int> ViewCase(int id, ViewCase viewuser);

        Task<ViewNotes> ViewNotes(int id);

        Task<bool> ViewNotes(int id, ViewNotes data, int userid);

        Task<bool> AssignCase(int id, string text, string region, int phy);

        Task<bool> CancelCase(int id, string text, string select);

        Task<bool> BlockCase(int id, string text);

        Task<ViewUpload> ViewUploads(int id);

        Task<bool> sendMail(int id, string[] FileName);

        Task<bool> DeleteFile(int id, string fileName);

        Task<Orders> Orders();

        Task<Orders> Orderss(string ProfessionType);

        Task<Orders> Ordersss(string vendorName);

        Task<bool> Orders(int id, Orders data);

        Task<bool> TransferCase(int id, string text, string select1, string select2);

        Task<bool> ClearCase(int id);

        Task<bool> SendAgreementCase(int id);

        Task<EncounterCase> EncounterCase(int id);

        Task<bool> EncounterCase(int id, EncounterCase data);

        Task<CloseCase> CloseCase(int id);

        Task<bool> CloseCase(int id, CloseCase data);

        Task<bool> CloseTheCase(int id);

        Task<bool> AdminUpload(IFormFile Filename, int Requestid);

    }
}
