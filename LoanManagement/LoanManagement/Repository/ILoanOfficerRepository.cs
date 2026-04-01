using LoanManagement.Models;

namespace LoanManagement.Repository
{
    public interface ILoanOfficerRepository
    {
        Task<IEnumerable<BackgroundVerification>> GetAssignedBVs(int officerId);
        Task<IEnumerable<LoanVerification>> GetAssignedLVs(int officerId);
        Task<bool> UpdateBVStatus(int bvId, string status, string remarks);
        Task<bool> UpdateLVStatus(int lvId, string status, string remarks);
        Task<IEnumerable<HelpRequest>> GetHelpReports();
    }
}
