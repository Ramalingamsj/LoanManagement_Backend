using LoanManagement.Models;

namespace LoanManagement.Service
{
    public interface IAdminService
    {
        Task<IEnumerable<User>> GetUsersByRole(int roleId);
        Task<bool> ApproveUser(int userId);
        Task<bool> RejectUser(int userId);
        Task<IEnumerable<LoanApplication>> GetLoanRequests();
        Task<bool> AssignToBackgroundVerification(int loanId, int officerId);
        Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications();
        Task<bool> UpdateBackgroundVerification(BackgroundVerification bv);
        Task<bool> DeleteBackgroundVerification(int id);
        Task<bool> AssignToLoanVerification(int loanId, int officerId);
        Task<IEnumerable<LoanVerification>> GetLoanVerifications();
        Task<bool> UpdateLoanVerification(LoanVerification lv);
        Task<bool> DeleteLoanVerification(int id);
        Task<IEnumerable<HelpRequest>> GetHelpRequests();
        Task<bool> UpdateHelpRequestStatus(int helpId, string status);
        Task<IEnumerable<Feedback>> GetFeedbacks();
    }
}
