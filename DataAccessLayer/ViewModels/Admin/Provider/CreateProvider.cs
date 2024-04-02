using DataAccessLayer.Models;
using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.ViewModels.Admin.Provider
{
    public class CreateProvider
    {
        public List<Region?> Regions { get; set; }
        public List<Physicianregion> PhyRegions { get; set; }
        public List<Role?> Roles { get; set; }




        public int Physicianid { get; set; }
        public string Aspnetuserid { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public short? Status { get; set; }
        public int? Roleid { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Email { get; set; }
        public string? SynEmail { get; set; }
        public string? Mobile { get; set; }
        public string? AltMobile { get; set; }
        public string? MedicalLicense { get; set; }
        public string? NPInumber { get; set; }

        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public int? Regionid { get; set; }
        public string? Zipcode { get; set; }
        public string Createdby { get; set; } = null!;
        public DateTime Createddate { get; set; }
        public string? Modifiedby { get; set; }
        public DateTime? Modifieddate { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessWebsite { get; set; }
        public string? AdminNotes { get; set; }


        public bool? IsAgreementDoc { get; set; }
        public bool? IsBackgroundCheck { get; set; }
        public bool? IsHippa { get; set; }
        public bool? IsDisclosure { get; set; }
        public bool? IsLicenseDoc { get; set; }

        public string? UploadFile { get; set; }
        public IFormFile? Filename { get; set; }



        public string? CheckBoxList {  get; set; }
        public List<int> List { get; set; }
        public int? providercount { get; set; }
    }
}
