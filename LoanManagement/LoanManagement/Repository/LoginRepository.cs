using LoanManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly LoanManagementContext _context;

        public LoginRepository(LoanManagementContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserById(int userId)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
            // Wait, let me check the property name for the navigation property in User model.
        }

        public async Task<bool> RegisterUser(User user)
        {
            _context.Users.Add(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateUser(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Role?> GetRoleById(int roleId)
        {
            return await _context.Roles.FindAsync(roleId);
        }
    }
}
