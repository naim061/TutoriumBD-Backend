using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.DTOs.Tutors;

namespace TutoriumBD.Services.Interfaces
{
    public interface ITutorService
    {
        Task<TutorDto> CreateTutorAsync(CreateTutorRequestDto request);
        Task<TutorDto> UpdateTutorAsync(UpdateTutorRequestDto request);
        Task<TutorDto?> GetTutorByIdAsync(int id);
        Task<IEnumerable<TutorDto>> GetAllTutorsAsync();
        Task<IEnumerable<TutorDto>> SearchTutorsAsync(string? subject, string? location, string? university);
        Task DeleteTutorAsync(int id);
    }
}
