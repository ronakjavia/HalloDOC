using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DataAccessLayer.ViewModels.Patient
{
    public class FamilyFriendReq
    {
        // Family/Friend Data
        public string FF_FirstName { get; set; }

        public string FF_LastName { get; set; }

        public string FF_PhoneNumber { get; set; }

        public string FF_Email { get; set; }

        public string? FF_RelationWithPatient { get; set; }

        public string Id { get; set; } = null!;
        // RequestClient Data
        public string? UserName { get; set; }

        public string? PassWord { get; set; }

        public string Notes { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public DateTime BirthDate { get; set; }

        public string Email { get; set; }

        public string Phonenumber { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zipcode { get; set; }

        public string RoomSite { get; set; }

        // Request Table
        public short Status { get; set; }

        // RequestWiseFile Data
        public string? UploadFile { get; set; }

        [Required]
        public IFormFile? Filename { get; set; }

        public decimal? latitude { get; set; }

        public decimal? longitude { get; set; }

    }
}
