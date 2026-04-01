using LoanManagement.Models;
using LoanManagement.Repository;

namespace LoanManagement.Service
{
    public class LoanOfficerService : ILoanOfficerService
    {
        private readonly ILoanOfficerRepository _loanOfficerRepository;

        public LoanOfficerService(ILoanOfficerRepository loanOfficerRepository)
        {
            _loanOfficerRepository = loanOfficerRepository;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerifications(int officerId)
        {
            return await _loanOfficerRepository.GetAssignedBVs(officerId);
        }

        public async Task<IEnumerable<LoanVerification>> GetLoanVerifications(int officerId)
        {
            return await _loanOfficerRepository.GetAssignedLVs(officerId);
        }

        public async Task<bool> ProcessBackgroundVerification(int bvId, string status, string remarks)
        {
            return await _loanOfficerRepository.UpdateBVStatus(bvId, status, remarks);
        }

        public async Task<bool> ProcessLoanVerification(int lvId, string status, string remarks)
        {
            return await _loanOfficerRepository.UpdateLVStatus(lvId, status, remarks);
        }

        public async Task<IEnumerable<HelpRequest>> GetHelpReports()
        {
            return await _loanOfficerRepository.GetHelpReports();
        }
    }
}
