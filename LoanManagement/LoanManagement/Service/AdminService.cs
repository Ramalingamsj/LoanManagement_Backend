using LoanManagement.Models;
using LoanManagement.Repository;

namespace LoanManagement.Service
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<IEnumerable<User>> GetUsersByRole(int roleId)
        {
            return await _adminRepository.GetUsersByRole(roleId);
        }

        public async Task<bool> ApproveUser(int userId)
        {
            return await _adminRepository.UpdateUserStatus(userId, true);
        }

        public async Task<bool> RejectUser(int userId)
        {
            return await _adminRepository.UpdateUserStatus(userId, false);
        }

        public async Task<IEnumerable<LoanApplication>> GetLoanRequests()
        {
            return await _adminRepository.GetAllLoanApplications();
        }

        public async Task<bool> AssignToBackgroundVerification(int loanId, int officerId)
        {
            var bv = new BackgroundVerification
            {
                LoanId = loanId,
                OfficerId = officerId,
                Status = "Pending",
                Remarks = "Assigned for Background Verification"
            };
            return await _adminRepository.AddBackgroundVerification(bv);
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications()
        {
            return await _adminRepository.GetBackgroundVerifications();
        }

        public async Task<bool> UpdateBackgroundVerification(BackgroundVerification bv)
        {
            return await _adminRepository.UpdateBackgroundVerification(bv);
        }

        public async Task<bool> DeleteBackgroundVerification(int id)
        {
            return await _adminRepository.DeleteBackgroundVerification(id);
        }

        public async Task<bool> AssignToLoanVerification(int loanId, int officerId)
        {
            var lv = new LoanVerification
            {
                LoanId = loanId,
                OfficerId = officerId,
                VerificationStatus = "Pending",
                Remarks = "Assigned for Loan Verification",
                VerifiedAt = DateTime.Now
            };
            return await _adminRepository.AddLoanVerification(lv);
        }

        public async Task<IEnumerable<LoanVerification>> GetLoanVerifications()
        {
            return await _adminRepository.GetLoanVerifications();
        }

        public async Task<bool> UpdateLoanVerification(LoanVerification lv)
        {
            return await _adminRepository.UpdateLoanVerification(lv);
        }

        public async Task<bool> DeleteLoanVerification(int id)
        {
            return await _adminRepository.DeleteLoanVerification(id);
        }

        public async Task<IEnumerable<HelpRequest>> GetHelpRequests()
        {
            return await _adminRepository.GetHelpRequests();
        }

        public async Task<bool> UpdateHelpRequestStatus(int helpId, string status)
        {
            return await _adminRepository.UpdateHelpRequestStatus(helpId, status);
        }

        public async Task<IEnumerable<Feedback>> GetFeedbacks()
        {
            return await _adminRepository.GetAllFeedbacks();
        }
    }
}
