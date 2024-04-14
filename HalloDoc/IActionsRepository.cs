
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;

internal interface IActionsRepository
{
    Task<bool> AdminUpload(IFormFile filename, int requestid);
    Task<bool> AssignCase(int id, string text, string region, int phy);
    Task<bool> BlockCase(int id, string text);
    Task<bool> CancelCase(int id, string text, string select);
    Task<bool> ClearCase(int id);
    Task<CloseCase> CloseCase(int id);
    Task<bool> CloseCase(int id, CloseCase data);
    Task<bool> CloseTheCase(int id);
    Task<bool> DeleteFile(int id, string fileName);
    Task<EncounterCase> EncounterCase(int id);
    Task<bool> EncounterCase(int id, EncounterCase data);
    Task<bool> Orders();
    Task<bool> Orders(int id, Orders data);
    Task<Orderdetail> Orderss(string professionType);
    Task<Orderdetail> Ordersss(string vendorName);
    Task<bool> sendMail(int id, string[] fileName);
    Task<bool> TransferCase(int id, string text, string select1, string select2);
    Task<bool> ViewCase(int id, ViewCase viewuser);
    Task<bool> ViewNotes(int id, ViewNotes data);
    Task<ViewNotes> ViewNotes(int id);
}