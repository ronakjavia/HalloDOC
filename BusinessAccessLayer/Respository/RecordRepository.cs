using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.Records;
using Microsoft.EntityFrameworkCore;

namespace BusinessAccessLayer.Respository
{
    public class RecordRepository:IRecordRepository
    {
        private readonly HalloDocDbContext _halloDocDbContext;

        public RecordRepository(HalloDocDbContext halloDocDbContext)
        {
            _halloDocDbContext = halloDocDbContext;
        }

        public async Task<Records> SearchRecords()
        {
            var data = from req in _halloDocDbContext.Requests
                       join reqcli in _halloDocDbContext.Requestclients
                       on req.Requestid equals reqcli.Requestid
                       join s in _halloDocDbContext.Statuses
                       on req.Status equals s.Id
                       join phy in _halloDocDbContext.Physicians
                       on req.Physicianid equals phy.Physicianid
                       into phyName
                       from z in phyName.DefaultIfEmpty()
                       join reqNote in _halloDocDbContext.Requestnotes
                       on req.Requestid equals reqNote.Requestid
                       into notes
                       from x in notes.DefaultIfEmpty()
                       where req.Isdeleted != true
                       select new SearchRecords
                       {
                           Requestid = req.Requestid,
                           PatientName = reqcli.Firstname + reqcli.Lastname,
                           DateOfService = req.Createddate,
                           Email = req.Email,
                           PhoneNumber = reqcli.Phonenumber,
                           Address = reqcli.Street + ", " + reqcli.City + ", " + reqcli.State,
                           ZipCode = reqcli.Zipcode,
                           RequestStatus = s.Name,
                           PhysicianName = z.Firstname,
                           PhysicianNote = x.Physiciannotes,
                           AdminNote = x.Adminnotes,
                           PatientNote = reqcli.Notes,

                       };

            var rec = new Records()
            {
                Status = _halloDocDbContext.Statuses.OrderBy(x => x.Id).ToList(),
                Requesttype = _halloDocDbContext.Requesttypes.OrderBy(x => x.Requesttypeid).ToList(),
                SearchRecord = data,
            };

            return rec;
        }

        public async Task<bool> DeleteRecord(int id)
        {
            var Req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            Req.Isdeleted = true;

            _halloDocDbContext.Requests.Update(Req);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Records> EmailLogs()
        {
            var EL = from el in _halloDocDbContext.Emaillogs
                     join req in _halloDocDbContext.Requests on el.Requestid equals req.Requestid
                     into reqName
                     from x in reqName.DefaultIfEmpty()
                     join phy in _halloDocDbContext.Physicians on el.Physicianid equals phy.Physicianid
                     into phyName
                     from y in phyName.DefaultIfEmpty()
                     join adm in _halloDocDbContext.Admins on el.Adminid equals adm.Adminid
                     into admName
                     from z in admName.DefaultIfEmpty()
                     join rl in _halloDocDbContext.Roles on el.Adminid equals rl.Roleid
                     into rls
                     from w in rls.DefaultIfEmpty()
                     select new EmailLogs
                     {
                         Recipient = x.Firstname,
                         Email = el.Emailid,
                         ConfirmationNumber = el.Confirmationnumber,
                         CreatedDate = el.Createdate,
                         SentDate = el.Sentdate,
                         Action = el.Action,
                         SentTry = el.Senttries,
                         RoleName = w.Name,
                         Sent = el.Isemailsent,
                     };

            var rec = new Records()
            {
                EmailLogs = EL,
                Roles = await _halloDocDbContext.Roles.ToListAsync(),
            };

            return rec;
        }

        public async Task<Records> PatientHistory()
        {
            var patientHistory = from u in _halloDocDbContext.Users
                       select new PatientHistory
                       {
                           Userid = u.Userid,
                           Firstname = u.Firstname,
                           Lastname = u.Lastname,
                           Email = u.Email,
                           PhoneNumber = u.Mobile,
                       };

            Records records = new Records()
            {
                PatientHistory = patientHistory,
            };

            return records;
        }

        public async Task<Records> PatientRecords(int id)
        {
            var patientRecords = from r in _halloDocDbContext.Requests
                      join s in _halloDocDbContext.Statuses
                      on r.Status equals s.Id
                      join reqtype in _halloDocDbContext.Requesttypes
                      on r.Requesttypeid equals reqtype.Requesttypeid
                      join p in _halloDocDbContext.Physicians
                      on r.Physicianid equals p.Physicianid
                      into phyId
                      from x in phyId.DefaultIfEmpty()
                      where r.Userid == id
                      select new PatientRecords
                      {
                          Requestid = r.Requestid,
                          Requesttype = reqtype.Name,
                          Confirmationnumber = r.Confirmationnumber,
                          Createddate = r.Createddate,
                          Email = r.Email,
                          Firstname = r.Firstname,
                          Physician = x.Firstname,
                          Status = s.Name,
                          FileCount = _halloDocDbContext.Requestwisefiles.Count(f => f.Requestid == r.Requestid && f.Isdeleted != true),
                      };

            Records records = new Records()
            {
                PatientRecords = patientRecords,
            };

            return records;
        }

        public async Task<Records> BlockHistory()
        {
            var req = from r in _halloDocDbContext.Requests
                      join rc in _halloDocDbContext.Requestclients
                      on r.Requestid equals rc.Requestid
                      where r.Status == 7
                      select new BlockHistory
                      {
                          RequestId = r.Requestid,
                          PatientName = rc.Firstname + " " + rc.Lastname,
                          CreatedDate = r.Createddate,
                          Email = rc.Email,
                          PhoneNumber = rc.Phonenumber,
                          Notes = rc.Notes,
                      };

            var rec = new Records()
            {
                BlockHistory = req,
            };

            return rec;
        }

        public async Task<bool> UnBlock(int id)
        {
            var req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            req.Status = 1;

            _halloDocDbContext.Requests.Update(req);
            await _halloDocDbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ViewCase> AdminViewCase(int id)
        {
            var Req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();

            var ReqClient = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var viewCase = new ViewCase();

            viewCase.Userid = Req.Userid;
            viewCase.Physicians = _halloDocDbContext.Physicians.ToList();
            viewCase.Regions = _halloDocDbContext.Regions.ToList();
            viewCase.CaseTags = _halloDocDbContext.Casetags.ToList();
            viewCase.Requestid = id;
            viewCase.Requestclientid = ReqClient.Requestclientid;
            viewCase.Notes = ReqClient.Notes;
            viewCase.Firstname = ReqClient.Firstname;
            viewCase.Lastname = ReqClient.Lastname;
            viewCase.Email = ReqClient.Email;
            viewCase.Phonenumber = ReqClient.Phonenumber;
            viewCase.Address = ReqClient.Street + ReqClient.City + " - " + ReqClient.Zipcode;
            viewCase.Region = ReqClient.State;

            return viewCase;
        }

        public async Task<ViewUpload> AdminViewUpload(int id)
        {
            Request Req = await _halloDocDbContext.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            Requestclient ReqCli = await _halloDocDbContext.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            List<Requestwisefile> ReqFile = await _halloDocDbContext.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

            ViewUpload data = new ViewUpload()
            {
                Userid = Req.Userid,
                Firstname = ReqCli.Firstname + " " + ReqCli.Lastname,
                Requestid = ReqCli.Requestid,
                requestwisefiles = ReqFile,
            };

            return data;
        }
    }
}
