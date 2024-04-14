using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.Records;

namespace BusinessAccessLayer.Respository.Interfaces
{
    public interface IRecordRepository
    {
        Task<Records> SearchRecords();

        Task<bool> DeleteRecord(int id);

        Task<Records> EmailLogs();

        Task<PatientHistory> PatientHistory();

        Task<PatientRecords> PatientRecords(int id);

        Task<Records> BlockHistory();

        Task<bool> UnBlock(int id);

        Task<ViewCase> AdminViewCase(int id);

        Task<ViewUpload> AdminViewUpload(int id);
    }
}
