using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.Entities;
using TutoriumBD.Core.Interfaces;
using TutoriumBD.Data.Context;

namespace TutoriumBD.Data.Repositories
{
    public class TutorRepository : ITutorRepository
    {
        private readonly TutoriumDbContext _context;

        public TutorRepository(TutoriumDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TutorProfile tutor)
        {
            await _context.TutorProfiles.AddAsync(tutor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TutorProfile tutor)
        {
            _context.TutorProfiles.Remove(tutor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TutorProfile>> GetAllAsync()
        {
            return await _context.TutorProfiles.Include(t => t.User).ToListAsync();
        }

        public async Task<TutorProfile?> GetByIdAsync(int id)
        {
            return await _context.TutorProfiles.Include(t => t.User)
                                               .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TutorProfile>> SearchAsync(string? subject, string? location, string? university)
        {
            var query = _context.TutorProfiles.Include(t => t.User).AsQueryable();

            if (!string.IsNullOrEmpty(subject))
                query = query.Where(t => t.Subjects.Contains(subject));

            if (!string.IsNullOrEmpty(location))
                query = query.Where(t => t.Location.Contains(location));

            if (!string.IsNullOrEmpty(university))
                query = query.Where(t => t.University.Contains(university));

            return await query.ToListAsync();
        }

        public async Task UpdateAsync(TutorProfile tutor)
        {
            _context.TutorProfiles.Update(tutor);
            await _context.SaveChangesAsync();
        }
    }
}
