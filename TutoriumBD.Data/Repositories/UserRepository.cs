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
    public class UserRepository : IUserRepository
    {
        private readonly TutoriumDbContext _context;

        public UserRepository(TutoriumDbContext context) => _context = context;

        public async Task<User?> GetByEmailAsync(string email)
            => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public Task<User?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }

}
