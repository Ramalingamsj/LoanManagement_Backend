using LoanManagement.Models;

namespace LoanManagement.Repository
{
    public interface ICustomerRepository
    {
        Task<bool> ApplyForLoan(LoanApplication loan);
        Task<IEnumerable<LoanApplication>> GetMyLoans(int customerId);
        Task<bool> AddHelpRequest(HelpRequest help);
        Task<IEnumerable<HelpRequest>> GetMyHelpRequests(int customerId);
        Task<bool> AddFeedback(Feedback feedback);
        Task<IEnumerable<LoanType>> GetLoanTypes();
    }
}
