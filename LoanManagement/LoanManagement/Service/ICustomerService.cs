using LoanManagement.Models;

namespace LoanManagement.Service
{
    public interface ICustomerService
    {
        Task<bool> ApplyForLoan(LoanApplication loan);
        Task<IEnumerable<LoanApplication>> GetMyLoans(int customerId);
        Task<bool> CreateHelpRequest(int customerId, string issue);
        Task<IEnumerable<HelpRequest>> GetMyHelpRequests(int customerId);
        Task<bool> SubmitFeedback(int customerId, string message);
        Task<IEnumerable<LoanType>> GetAvailableLoanTypes();
    }
}
