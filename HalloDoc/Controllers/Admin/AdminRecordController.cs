using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels.Admin.Records;
using Microsoft.AspNetCore.Mvc;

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

        public async Task<IActionResult> EmailLogs()
        {
            return View();
        }

        public async Task<IActionResult> SMSLogs()
        {
            return View();
        }

        public async Task<IActionResult> PatientHistory()
        {
            var req = from r in db.Requests
                      select new PatientHistory
                      {
                          Requestid = r.Requestid,
                          Firstname = r.Firstname,
                          Lastname = r.Lastname,
                          Email = r.Email,
                          PhoneNumber = r.Phonenumber,
                      };

            return View(req);
        }

        public async Task<IActionResult> PatientRecords()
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
                      };

            return View(req);
        }

        public async Task<IActionResult> BlockedHistory()
        {
            return View();
        }

    }
}
