using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.ViewModels.Patient
{
    public class Profile
    {
        // RequestClient Data
        public int Requestid { get; set; }

        public string Notes { get; set; }

        public string Firstname { get; set; } = null!;
        
        public string? Lastname { get; set; }

        public string? Email { get; set; }
        
        public string? Phonenumber { get; set; }

        public DateTime BirthDate { get; set; }

        public string? Street { get; set; }
        
        public string? City { get; set; }

        public string? State { get; set; }

        public string? Zipcode { get; set; }


        // Request Table
        public int? Userid { get; set; }

        public short Status { get; set; }

        // RequestWiseFile Data
        public int Requestid2 { get; set; }

        public string? Filename { get; set; }

        public DateTime Createddate { get; set; }

        public IFormFile? UploadFile { get; set; }

        public decimal? latitude { get; set; }

        public decimal? longitude { get; set; }
    }
}
