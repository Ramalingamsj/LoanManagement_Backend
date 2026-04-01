using LoanManagement.Models;
using LoanManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("users/{roleId}")]
        public async Task<IActionResult> GetUsersByRole(int roleId)
        {
            return Ok(await _adminService.GetUsersByRole(roleId));
        }

        [HttpPatch("users/{userId}/approve")]
        public async Task<IActionResult> ApproveUser(int userId)
        {
            var result = await _adminService.ApproveUser(userId);
            if (!result) return NotFound();
            return Ok(new { message = "User approved" });
        }

        [HttpPatch("users/{userId}/reject")]
        public async Task<IActionResult> RejectUser(int userId)
        {
            var result = await _adminService.RejectUser(userId);
            if (!result) return NotFound();
            return Ok(new { message = "User rejected" });
        }

        [HttpGet("loan-requests")]
        public async Task<IActionResult> GetLoanRequests()
        {
            return Ok(await _adminService.GetLoanRequests());
        }

        [HttpPost("assign-bv")]
        public async Task<IActionResult> AssignBV([FromBody] BVAssignmentRequest request)
        {
            var result = await _adminService.AssignToBackgroundVerification(request.LoanId, request.OfficerId);
            if (!result) return BadRequest();
            return Ok(new { message = "Assigned for Background Verification" });
        }

        [HttpGet("background-verifications")]
        public async Task<IActionResult> GetBVs()
        {
            return Ok(await _adminService.GetBackgroundVerifications());
        }

        [HttpPut("background-verifications")]
        public async Task<IActionResult> UpdateBV([FromBody] BackgroundVerification bv)
        {
            var result = await _adminService.UpdateBackgroundVerification(bv);
            if (!result) return BadRequest();
            return Ok(new { message = "Background Verification Updated" });
        }

        [HttpDelete("background-verifications/{id}")]
        public async Task<IActionResult> DeleteBV(int id)
        {
            var result = await _adminService.DeleteBackgroundVerification(id);
            if (!result) return NotFound();
            return Ok(new { message = "Background Verification Deleted" });
        }

        [HttpPost("assign-lv")]
        public async Task<IActionResult> AssignLV([FromBody] LVAssignmentRequest request)
        {
            var result = await _adminService.AssignToLoanVerification(request.LoanId, request.OfficerId);
            if (!result) return BadRequest();
            return Ok(new { message = "Assigned for Loan Verification" });
        }

        [HttpGet("loan-verifications")]
        public async Task<IActionResult> GetLVs()
        {
            return Ok(await _adminService.GetLoanVerifications());
        }

        [HttpPut("loan-verifications")]
        public async Task<IActionResult> UpdateLV([FromBody] LoanVerification lv)
        {
            var result = await _adminService.UpdateLoanVerification(lv);
            if (!result) return BadRequest();
            return Ok(new { message = "Loan Verification Updated" });
        }

        [HttpDelete("loan-verifications/{id}")]
        public async Task<IActionResult> DeleteLV(int id)
        {
            var result = await _adminService.DeleteLoanVerification(id);
            if (!result) return NotFound();
            return Ok(new { message = "Loan Verification Deleted" });
        }

        [HttpGet("help-requests")]
        public async Task<IActionResult> GetHelpRequests()
        {
            return Ok(await _adminService.GetHelpRequests());
        }

        [HttpPatch("help-requests/{helpId}")]
        public async Task<IActionResult> UpdateHelpStatus(int helpId, [FromBody] string status)
        {
            var result = await _adminService.UpdateHelpRequestStatus(helpId, status);
            if (!result) return NotFound();
            return Ok(new { message = "Help Request Status Updated" });
        }

        [HttpGet("feedbacks")]
        public async Task<IActionResult> GetFeedbacks()
        {
            return Ok(await _adminService.GetFeedbacks());
        }

        public class BVAssignmentRequest { public int LoanId { get; set; } public int OfficerId { get; set; } }
        public class LVAssignmentRequest { public int LoanId { get; set; } public int OfficerId { get; set; } }
    }
}
