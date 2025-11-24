using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.DTOs.Tutors
{
    public class TutorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!; // from related Users table
        public string Bio { get; set; } = null!;
        public int ExperienceYears { get; set; }
        public string Subjects { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string University { get; set; } = null!;
        public decimal HourlyRate { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? NIDPictureUrl { get; set; }
        public string? UniversityIdCardUrl { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? AvailableDays { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public bool Status { get; set; }
    }

}
