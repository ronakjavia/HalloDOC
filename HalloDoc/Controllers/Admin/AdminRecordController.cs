using DataAccessLayer.DataContext;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Admin.Actions;
using DataAccessLayer.ViewModels.Admin.Records;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalloDoc.Controllers.Admin
{
    public class AdminRecordController : Controller
    {
        private readonly HalloDocDbContext db;

        public AdminRecordController(HalloDocDbContext db)
        {
            this.db = db;
        }

        public async Task<IActionResult> SearchRecords()
        {
            var data = from req in db.Requests
                       join reqcli in db.Requestclients
                       on req.Requestid equals reqcli.Requestid
                       join s in db.Statuses
                       on req.Status equals s.Id
                       join phy in db.Physicians
                       on req.Physicianid equals phy.Physicianid
                       into phyName
                       from z in phyName.DefaultIfEmpty()
                       join reqNote in db.Requestnotes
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
                Status = db.Statuses.OrderBy(x => x.Id).ToList(),
                Requesttype = db.Requesttypes.OrderBy(x => x.Requesttypeid).ToList(),
                SearchRecord = data,
            };

            return View(rec);
        }

        public async Task<IActionResult> DeleteRecord(int id)
        {
            var Req = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            Req.Isdeleted = true;

            db.Requests.Update(Req);
            await db.SaveChangesAsync();

            return RedirectToAction("SearchRecords");
        }

        public async Task<IActionResult> EmailLogs()
        {
            var EL = from el in db.Emaillogs
                     join req in db.Requests on el.Requestid equals req.Requestid
                     into reqName
                     from x in reqName.DefaultIfEmpty()
                     join phy in db.Physicians on el.Physicianid equals phy.Physicianid
                     into phyName
                     from y in phyName.DefaultIfEmpty()
                     join adm in db.Admins on el.Adminid equals adm.Adminid
                     into admName
                     from z in admName.DefaultIfEmpty()
                     join rl in db.Roles on el.Adminid equals rl.Roleid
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
                Roles = await db.Roles.ToListAsync(),
            };

            return View(rec);
        }

        public async Task<IActionResult> SMSLogs()
        {
            return View();
        }

        public async Task<IActionResult> PatientHistory()
        {
            var User = from u in db.Users
                      select new PatientHistory
                      {
                          Userid = u.Userid,
                          Firstname = u.Firstname,
                          Lastname = u.Lastname,
                          Email = u.Email,
                          PhoneNumber = u.Mobile,
                      };

            return View(User);
        }

        public async Task<IActionResult> PatientRecords(int id)
        {
            var req = from r in db.Requests
                      join s in db.Statuses
                      on r.Status equals s.Id
                      join reqtype in db.Requesttypes
                      on r.Requesttypeid equals reqtype.Requesttypeid
                      join p in db.Physicians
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
                          FileCount = db.Requestwisefiles.Count(f => f.Requestid == r.Requestid && f.Isdeleted != true),
                      };

            return View(req);
        }

        public async Task<IActionResult> BlockHistory()
        {
            var req = from r in db.Requests
                      join rc in db.Requestclients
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

            return View(rec);
        }

        public async Task<IActionResult> UnBlock(int id)
        {
            var req = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();

            req.Status = 1;

            db.Requests.Update(req);
            await db.SaveChangesAsync();

            return RedirectToAction("BlockHistory");
        }

        public async Task<IActionResult> AdminViewCase(int id)
        {
            var Req = await db.Requests.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            ViewBag.ReqStatus = Req.Status;
            ViewBag.ReqTypeId = Req.Requesttypeid;

            var ReqClient = await db.Requestclients.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            var viewCase = new ViewCase();

            viewCase.Userid = Req.Userid;
            viewCase.Physicians = db.Physicians.ToList();
            viewCase.Regions = db.Regions.ToList();
            viewCase.CaseTags = db.Casetags.ToList();
            viewCase.Requestid = id;
            viewCase.Requestclientid = ReqClient.Requestclientid;
            viewCase.Notes = ReqClient.Notes;
            viewCase.Firstname = ReqClient.Firstname;
            viewCase.Lastname = ReqClient.Lastname;
            viewCase.Email = ReqClient.Email;
            viewCase.Phonenumber = ReqClient.Phonenumber;
            viewCase.Address = ReqClient.Street + ReqClient.City + " - " + ReqClient.Zipcode;
            viewCase.Region = ReqClient.State;

            return View(viewCase);
        }

        public async Task<IActionResult> AdminViewUpload(int id)
        {
            Request Req = await db.Requests.Where(x => x.Requestid == id).SingleOrDefaultAsync();
            Requestclient ReqCli = await db.Requestclients.Where(x => x.Requestid == id).FirstOrDefaultAsync();
            List<Requestwisefile> ReqFile = await db.Requestwisefiles.Where(x => x.Requestid == id && x.Isdeleted != true).ToListAsync();

            ViewUpload data = new ViewUpload()
            {
                Userid = Req.Userid,
                Firstname = ReqCli.Firstname + " " + ReqCli.Lastname,
                Requestid = ReqCli.Requestid,
                requestwisefiles = ReqFile,
            };

            ViewBag.ID = id;

            return View(data);
        }
    }
}
