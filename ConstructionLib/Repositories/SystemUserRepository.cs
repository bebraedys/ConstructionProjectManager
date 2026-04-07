using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories
{
    /// <summary>
    /// Репозиторий пользователей
    /// </summary>
    public class SystemUserRepository : IUserRepository
    {
        private readonly ConstructionDbContext _context;

        public SystemUserRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SystemUser>> GetAllAsync()
        {
            return await _context.SystemUsers.ToListAsync();
        }

        public async Task<SystemUser?> GetByIdAsync(int id)
        {
            return await _context.SystemUsers.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<SystemUser?> GetByUsernameAsync(string username)
        {
            return await _context.SystemUsers.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<IEnumerable<SystemUser>> GetByRoleAsync(UserRole role)
        {
            return await _context.SystemUsers
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task<SystemUser> AddAsync(SystemUser entity)
        {
            await _context.SystemUsers.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<SystemUser> UpdateAsync(SystemUser entity)
        {
            _context.SystemUsers.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user != null)
            {
                _context.SystemUsers.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SystemUsers.AnyAsync(u => u.Id == id);
        }
    }
}
