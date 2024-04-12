using DataAccessLayer.ViewModels.Admin.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IActionsRepository
    {
        Task<ViewCase> ViewCase(int id);

        Task<ViewCase> ViewCase(int id, ViewCase viewuser);

        Task<ViewNotes> ViewNotes(int id);

        Task<ViewNotes> ViewNotes(int id, ViewNotes data);

        Task<bool> AssignCase(int id, string text, string region, int phy);

        public Task<IActionResult> CancelCase(int id, string text, string select);

        public Task<bool> BlockCase(int id);

        public Task<IActionResult> BlockCase(int id, string text);

        public Task<ViewUpload> ViewUploads(int id);

        public Task<bool> sendMail(int id, string[] FileName);

        public Task<bool> DeleteFile(int id, string fileName);

        public Task<Orders> Orders();

        public Task<Orders> Orderss(string ProfessionType, string vendorName);

        public Task<bool> Orders(int id, Orders data);

        public Task<bool> TransferCase(int id, string text, string select1, string select2);

        public Task<bool> ClearCase(int id);

        public Task<bool> SendAgreementCase(int id);

        public Task<EncounterCase> EncounterCase(int id);

        public Task<bool> EncounterCase(int id, EncounterCase data);

        public Task<CloseCase> CloseCase(int id);

        public Task<bool> CloseCase(int id, CloseCase data);

        public Task<bool> CloseTheCase(int id);

        public Task<bool> AdminUpload(IFormFile Filename, int Requestid);

    }
}
