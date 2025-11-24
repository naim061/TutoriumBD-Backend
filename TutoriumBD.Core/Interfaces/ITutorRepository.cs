using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.Entities;

namespace TutoriumBD.Core.Interfaces
{
    public interface ITutorRepository
    {
        Task<TutorProfile?> GetByIdAsync(int id);
        Task<IEnumerable<TutorProfile>> GetAllAsync();
        Task<IEnumerable<TutorProfile>> SearchAsync(string? subject, string? location, string? university);
        Task AddAsync(TutorProfile tutor);
        Task UpdateAsync(TutorProfile tutor);
        Task DeleteAsync(TutorProfile tutor);
    }
}
