using LoanManagement.Models;
using LoanManagement.Repository;

namespace LoanManagement.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<bool> ApplyForLoan(LoanApplication loan)
        {
            loan.Status = "Pending"; // Initial status
            loan.CreatedAt = DateTime.UtcNow;
            return await _customerRepository.ApplyForLoan(loan);
        }

        public async Task<IEnumerable<LoanApplication>> GetMyLoans(int customerId)
        {
            return await _customerRepository.GetMyLoans(customerId);
        }

        public async Task<bool> CreateHelpRequest(int customerId, string issue)
        {
            var help = new HelpRequest
            {
                CustomerId = customerId,
                Issue = issue,
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };
            return await _customerRepository.AddHelpRequest(help);
        }

        public async Task<IEnumerable<HelpRequest>> GetMyHelpRequests(int customerId)
        {
            return await _customerRepository.GetMyHelpRequests(customerId);
        }

        public async Task<bool> SubmitFeedback(int customerId, string message)
        {
            var f = new Feedback
            {
                CustomerId = customerId,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };
            return await _customerRepository.AddFeedback(f);
        }

        public async Task<IEnumerable<LoanType>> GetAvailableLoanTypes()
        {
            return await _customerRepository.GetLoanTypes();
        }
    }
}
