using DataAccessLayer.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.ViewModels.Patient
{
    public class Profile
    {
        // RequestClient Data

        public List<Region> Regions { get; set; }




        public string Firstname { get; set; } = null!;

        public string? Lastname { get; set; }

        public string? Email { get; set; }

        public string? Phonenumber { get; set; }

        public DateTime BirthDate { get; set; }

        public string? Street { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Zipcode { get; set; }

        public int? Userid { get; set; }

    }
}
