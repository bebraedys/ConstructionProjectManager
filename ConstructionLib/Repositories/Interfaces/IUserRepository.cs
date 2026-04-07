using ConstructionLib.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<SystemUser>> GetAllAsync();
        Task<SystemUser?> GetByIdAsync(int id);
        Task<SystemUser?> GetByUsernameAsync(string username);
        Task<IEnumerable<SystemUser>> GetByRoleAsync(UserRole role);
        Task<SystemUser> AddAsync(SystemUser entity);
        Task<SystemUser> UpdateAsync(SystemUser entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
