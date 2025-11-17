using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkillForge.Domain.Entities;
using SkillForge.Domain.Repositories;
using SkillForge.Infrastructure.Data.Contexts;

namespace SkillForge.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SkillForgeDbContext _db;

        public UserRepository(SkillForgeDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            return await _db.Users.FindAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
    }
}
