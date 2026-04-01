using LoanManagement.Models;

namespace LoanManagement.Repository
{
    public interface IAdminRepository
    {
        Task<IEnumerable<User>> GetUsersByRole(int roleId);
        Task<User?> GetUserById(int userId);
        Task<bool> UpdateUserStatus(int userId, bool isApproved);
        Task<IEnumerable<LoanApplication>> GetAllLoanApplications();
        Task<LoanApplication?> GetLoanApplicationById(int loanId);
        Task<bool> AssignOfficerToLoan(LoanAssignment assignment);
        Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications();
        Task<bool> AddBackgroundVerification(BackgroundVerification bv);
        Task<bool> UpdateBackgroundVerification(BackgroundVerification bv);
        Task<bool> DeleteBackgroundVerification(int id);
        Task<IEnumerable<LoanVerification>> GetLoanVerifications();
        Task<bool> AddLoanVerification(LoanVerification lv);
        Task<bool> UpdateLoanVerification(LoanVerification lv);
        Task<bool> DeleteLoanVerification(int id);
        Task<IEnumerable<HelpRequest>> GetHelpRequests();
        Task<bool> UpdateHelpRequestStatus(int helpId, string status);
        Task<IEnumerable<Feedback>> GetAllFeedbacks();
    }
}
