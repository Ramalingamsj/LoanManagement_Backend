using LoanManagement.Models;
using LoanManagement.Models.DTOs;

namespace LoanManagement.Repository
{
    public interface ILoginRepository
    {
        Task<User?> GetUserByUsername(string username);
        Task<User?> GetUserById(int userId);
        Task<bool> RegisterUser(User user);
        Task<bool> UpdateUser(User user);
        Task<Role?> GetRoleById(int roleId);
    }
}
