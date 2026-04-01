using LoanManagement.Models;
using LoanManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("loan-types")]
        public async Task<IActionResult> GetLoanTypes()
        {
            return Ok(await _customerService.GetAvailableLoanTypes());
        }

        [HttpPost("apply-loan")]
        public async Task<IActionResult> ApplyLoan([FromBody] LoanApplication loan)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            loan.CustomerId = int.Parse(userIdStr);
            var result = await _customerService.ApplyForLoan(loan);
            if (!result) return BadRequest(new { message = "Loan application failed" });

            return Ok(new { message = "Loan applied successfully" });
        }

        [HttpGet("my-loans")]
        public async Task<IActionResult> GetMyLoans()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            return Ok(await _customerService.GetMyLoans(userId));
        }

        [HttpPost("help")]
        public async Task<IActionResult> RequestHelp([FromBody] HelpRequestDTO helpRequest)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            var result = await _customerService.CreateHelpRequest(userId, helpRequest.Issue);
            if (!result) return BadRequest();

            return Ok(new { message = "Help request submitted" });
        }

        [HttpGet("my-help-requests")]
        public async Task<IActionResult> GetMyHelp()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            return Ok(await _customerService.GetMyHelpRequests(userId));
        }

        [HttpPost("feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackDTO feedback)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            var result = await _customerService.SubmitFeedback(userId, feedback.Message);
            if (!result) return BadRequest();

            return Ok(new { message = "Feedback submitted" });
        }

        public class HelpRequestDTO { public string Issue { get; set; } = null!; }
        public class FeedbackDTO { public string Message { get; set; } = null!; }
    }
}
