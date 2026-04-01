using LoanManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly LoanManagementContext _context;

        public AdminRepository(LoanManagementContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetUsersByRole(int roleId)
        {
            return await _context.Users.Where(u => u.RoleId == roleId || roleId == 0).ToListAsync();
        }

        public async Task<User?> GetUserById(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<bool> UpdateUserStatus(int userId, bool isApproved)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;
            user.IsApproved = isApproved;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<LoanApplication>> GetAllLoanApplications()
        {
            return await _context.LoanApplications
                        .Include(l => l.Customer)
                        .Include(l => l.LoanType)
                        .ToListAsync();
        }

        public async Task<LoanApplication?> GetLoanApplicationById(int loanId)
        {
            return await _context.LoanApplications.FindAsync(loanId);
        }

        public async Task<bool> AssignOfficerToLoan(LoanAssignment assignment)
        {
            _context.LoanAssignments.Add(assignment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications()
        {
            return await _context.BackgroundVerifications
                        .Include(bv => bv.Loan)
                        .Include(bv => bv.Officer)
                        .ToListAsync();
        }

        public async Task<bool> AddBackgroundVerification(BackgroundVerification bv)
        {
            _context.BackgroundVerifications.Add(bv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateBackgroundVerification(BackgroundVerification bv)
        {
            _context.BackgroundVerifications.Update(bv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteBackgroundVerification(int id)
        {
            var bv = await _context.BackgroundVerifications.FindAsync(id);
            if (bv == null) return false;
            _context.BackgroundVerifications.Remove(bv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<LoanVerification>> GetLoanVerifications()
        {
            return await _context.LoanVerifications
                        .Include(lv => lv.Loan)
                        .Include(lv => lv.Officer)
                        .ToListAsync();
        }

        public async Task<bool> AddLoanVerification(LoanVerification lv)
        {
            _context.LoanVerifications.Add(lv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateLoanVerification(LoanVerification lv)
        {
            _context.LoanVerifications.Update(lv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteLoanVerification(int id)
        {
            var lv = await _context.LoanVerifications.FindAsync(id);
            if (lv == null) return false;
            _context.LoanVerifications.Remove(lv);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _context.HelpRequests.Include(h => h.Customer).ToListAsync();
        }

        public async Task<bool> UpdateHelpRequestStatus(int helpId, string status)
        {
            var hr = await _context.HelpRequests.FindAsync(helpId);
            if (hr == null) return false;
            hr.Status = status;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Feedback>> GetAllFeedbacks()
        {
            return await _context.Feedbacks.Include(f => f.Customer).ToListAsync();
        }
    }
}
