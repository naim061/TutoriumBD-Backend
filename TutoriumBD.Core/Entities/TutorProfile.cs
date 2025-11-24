using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.Entities
{
    public class TutorProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }  // FK to Users
        public string Name { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public int ExperienceYears { get; set; }
        public string Subjects { get; set; } = null!; // comma-separated
        public string Location { get; set; } = null!;
        public string University { get; set; } = null!;
        public decimal HourlyRate { get; set; }

        // Optional contact and address info
        public string? MobileNumber { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? AvailableDays { get; set; }

        // File paths for uploaded documents
        public string? ProfilePicturePath { get; set; }
        public string? NIDPicturePath { get; set; }
        public string? UniversityIdCardPath { get; set; }

        // Timestamps and status
        public DateTime? CreatedAt { get; set; }
        public bool Status { get; set; } = true;

        // Navigation
        public User User { get; set; } = null!;
    }

}
