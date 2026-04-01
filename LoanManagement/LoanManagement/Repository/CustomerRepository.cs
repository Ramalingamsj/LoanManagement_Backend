using LoanManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly LoanManagementContext _context;

        public CustomerRepository(LoanManagementContext context)
        {
            _context = context;
        }

        public async Task<bool> ApplyForLoan(LoanApplication loan)
        {
            _context.LoanApplications.Add(loan);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<LoanApplication>> GetMyLoans(int customerId)
        {
            return await _context.LoanApplications
                        .Where(l => l.CustomerId == customerId)
                        .Include(l => l.LoanType)
                        .ToListAsync();
        }

        public async Task<bool> AddHelpRequest(HelpRequest help)
        {
            _context.HelpRequests.Add(help);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<HelpRequest>> GetMyHelpRequests(int customerId)
        {
            return await _context.HelpRequests.Where(h => h.CustomerId == customerId).ToListAsync();
        }

        public async Task<bool> AddFeedback(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<LoanType>> GetLoanTypes()
        {
            return await _context.LoanTypes.ToListAsync();
        }
    }
}
