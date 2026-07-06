using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> UsernameExistsAsync(string username);
        Task<User> CreateAsync(User user);

        Task<User> GetByIdAsync(int userId);
        Task<User> GetByUsernameAsync(string username);
        Task<IEnumerable<User>> GetAllAsync();
        Task<bool> AddAsync(User entity);
        Task<bool> UpdateAsync(User entity);
        Task<bool> SoftDeleteAsync(int userId);   // sets IsActive = false
        Task<bool> ActivateAsync(int userId);     // sets IsActive = true
    }
}
