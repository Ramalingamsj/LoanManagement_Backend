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
    [Authorize(Roles = "LoanOfficer")]
    public class LoanOfficerController : ControllerBase
    {
        private readonly ILoanOfficerService _loanOfficerService;

        public LoanOfficerController(ILoanOfficerService loanOfficerService)
        {
            _loanOfficerService = loanOfficerService;
        }

        [HttpGet("my-background-verifications")]
        public async Task<IActionResult> GetMyBVs()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            return Ok(await _loanOfficerService.GetBackgroundVerifications(userId));
        }

        [HttpGet("my-loan-verifications")]
        public async Task<IActionResult> GetMyLVs()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);
            return Ok(await _loanOfficerService.GetLoanVerifications(userId));
        }

        [HttpPatch("process-bv/{bvId}")]
        public async Task<IActionResult> ProcessBV(int bvId, [FromBody] VerificationUpdateDTO request)
        {
            var result = await _loanOfficerService.ProcessBackgroundVerification(bvId, request.Status, request.Remarks);
            if (!result) return BadRequest();
            return Ok(new { message = "Background Verification Processed" });
        }

        [HttpPatch("process-lv/{lvId}")]
        public async Task<IActionResult> ProcessLV(int lvId, [FromBody] VerificationUpdateDTO request)
        {
            var result = await _loanOfficerService.ProcessLoanVerification(lvId, request.Status, request.Remarks);
            if (!result) return BadRequest();
            return Ok(new { message = "Loan Verification Processed" });
        }

        [HttpGet("help-reports")]
        public async Task<IActionResult> GetHelpReports()
        {
            return Ok(await _loanOfficerService.GetHelpReports());
        }

        public class VerificationUpdateDTO
        {
            public string Status { get; set; } = null!;
            public string Remarks { get; set; } = null!;
        }
    }
}
