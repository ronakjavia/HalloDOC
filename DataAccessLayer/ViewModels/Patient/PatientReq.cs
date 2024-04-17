using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using DataAccessLayer.Models;

namespace DataAccessLayer.ViewModels.Patient
{
    public class PatientReq
    {
        // RequestClient Data

        public List<Region> Regions { get; set; }


        public int? Userid { get; set; }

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

        public IFormFile? Filename{ get; set; }

        public string? Relation { get; set; }

        public decimal? latitude { get; set; }
        
        public decimal? longitude { get; set; }


    }
}
