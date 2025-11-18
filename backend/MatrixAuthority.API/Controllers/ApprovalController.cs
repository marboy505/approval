using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MatrixAuthority.API.Models;
using MatrixAuthority.API.Services;
using MatrixAuthority.API.Attributes;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [HttpPost]
        public async Task<ActionResult<ApprovalRequest>> CreateApprovalRequest([FromBody] ApprovalRequest approvalRequest)
        {
            try
            {
                var result = await _approvalService.CreateApprovalRequestAsync(approvalRequest);
                return CreatedAtAction(nameof(GetApprovalRequestById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetAllApprovalRequests()
        {
            // Get userId from JWT claims
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            // Use user-filtered version
            var approvalRequests = await _approvalService.GetAllApprovalRequestsAsync(userId);
            return Ok(approvalRequests);
        }

        [HttpGet("my-requests")]
        public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetMyRequests()
        {
            // Get userId from JWT claims
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            var approvalRequests = await _approvalService.GetMyRequestsAsync(userId);
            return Ok(approvalRequests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalRequest>> GetApprovalRequestById(int id)
        {
            var approvalRequest = await _approvalService.GetApprovalRequestByIdAsync(id);
            if (approvalRequest == null)
            {
                return NotFound();
            }
            return Ok(approvalRequest);
        }

        [HttpPost("{requestId}/steps/{stepId}/approve")]
        [AuthorizeApprover]
        public async Task<ActionResult<ApprovalStepInstance>> ApproveStep(int requestId, int stepId, [FromBody] ApproveStepRequest? request = null)
        {
            try
            {
                // Get userId from JWT claims
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var result = await _approvalService.ApproveStepAsync(requestId, stepId, userId, request?.Comment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{requestId}/steps/{stepId}/reject")]
        [AuthorizeApprover]
        public async Task<ActionResult<ApprovalStepInstance>> RejectStep(int requestId, int stepId, [FromBody] RejectStepRequest? request = null)
        {
            try
            {
                // Get userId from JWT claims
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var result = await _approvalService.RejectStepAsync(requestId, stepId, userId, request?.Comment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}/cancel")]
        public async Task<ActionResult<ApprovalRequest>> CancelRequest(int id)
        {
            try
            {
                // Get userId from JWT claims
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized(new { error = "User not authenticated" });
                }

                var result = await _approvalService.CancelRequestAsync(id, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("my-approvals")]
        public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetMyApprovals()
        {
            // Get userId from JWT claims
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            var approvalRequests = await _approvalService.GetApprovalsForUserAsync(userId);
            return Ok(approvalRequests);
        }

        [HttpGet("user/{userId}")]
        [RequirePermission("admin")]
        public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetApprovalsForUser(int userId)
        {
            var approvalRequests = await _approvalService.GetApprovalsForUserAsync(userId);
            return Ok(approvalRequests);
        }

        [HttpGet("{id}/steps")]
        public async Task<ActionResult<IEnumerable<ApprovalStepInstance>>> GetApprovalSteps(int id)
        {
            var steps = await _approvalService.GetApprovalStepsAsync(id);
            return Ok(steps);
        }
    }

    public class ApproveStepRequest
    {
        public int UserId { get; set; }
        public string? Comment { get; set; }
    }

    public class RejectStepRequest
    {
        public int UserId { get; set; }
        public string? Comment { get; set; }
    }

    public class CancelRequestRequest
    {
        public int UserId { get; set; }
    }
}