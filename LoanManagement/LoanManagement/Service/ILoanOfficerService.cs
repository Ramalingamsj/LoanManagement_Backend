using LoanManagement.Models;

namespace LoanManagement.Service
{
    public interface ILoanOfficerService
    {
        Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications(int officerId);
        Task<IEnumerable<LoanVerification>> GetLoanVerifications(int officerId);
        Task<bool> ProcessBackgroundVerification(int bvId, string status, string remarks);
        Task<bool> ProcessLoanVerification(int lvId, string status, string remarks);
        Task<IEnumerable<HelpRequest>> GetHelpReports();
    }
}
