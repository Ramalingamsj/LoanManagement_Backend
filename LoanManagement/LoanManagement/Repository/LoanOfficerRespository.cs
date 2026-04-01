using LoanManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Repository
{
    public class LoanOfficerRepository : ILoanOfficerRepository
    {
        private readonly LoanManagementContext _context;

        public LoanOfficerRepository(LoanManagementContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetAssignedBVs(int officerId)
        {
            return await _context.BackgroundVerifications
                        .Where(bv => bv.OfficerId == officerId)
                        .Include(bv => bv.Loan!)
                        .ThenInclude(l => l.Customer!)
                        .ToListAsync();
        }

        public async Task<IEnumerable<LoanVerification>> GetAssignedLVs(int officerId)
        {
            return await _context.LoanVerifications
                        .Where(lv => lv.OfficerId == officerId)
                        .Include(lv => lv.Loan!)
                        .ThenInclude(l => l.Customer!)
                        .ToListAsync();
        }

        public async Task<bool> UpdateBVStatus(int bvId, string status, string remarks)
        {
            var bv = await _context.BackgroundVerifications.FindAsync(bvId);
            if (bv == null) return false;
            bv.Status = status;
            bv.Remarks = remarks;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateLVStatus(int lvId, string status, string remarks)
        {
            var lv = await _context.LoanVerifications.FindAsync(lvId);
            if (lv == null) return false;
            lv.VerificationStatus = status;
            lv.Remarks = remarks;
            lv.VerifiedAt = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<HelpRequest>> GetHelpReports()
        {
            return await _context.HelpRequests.Include(h => h.Customer).ToListAsync();
        }
    }
}
