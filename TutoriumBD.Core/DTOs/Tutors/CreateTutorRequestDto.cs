using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.DTOs.Tutors
{
    public class CreateTutorRequestDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public int ExperienceYears { get; set; }
        public string Subjects { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string University { get; set; } = null!;
        public decimal HourlyRate { get; set; }

        // Optional contact and address info
        public string? MobileNumber { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? AvailableDays { get; set; }

        // IFormFile for uploading
        public IFormFile? ProfilePicture { get; set; }
        public IFormFile? NIDPicture { get; set; }
        public IFormFile? UniversityIdCard { get; set; } // new file for university ID

        // Optional status (if you want to allow setting it on creation)
        public bool Status { get; set; } = true;
    }

}
