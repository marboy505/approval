using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Services;
using MatrixAuthority.API.Data;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IApprovalService _approvalService;

        public DashboardController(ApplicationDbContext context, IApprovalService approvalService)
        {
            _context = context;
            _approvalService = approvalService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult> GetDashboardStats()
        {
            try
            {
                var totalApprovals = await _context.ApprovalRequests.CountAsync();
                var pendingApprovals = await _context.ApprovalRequests
                    .Where(a => a.Status == "pending")
                    .CountAsync();
                var completedApprovals = await _context.ApprovalRequests
                    .Where(a => a.Status == "approved")
                    .CountAsync();
                var rejectedApprovals = await _context.ApprovalRequests
                    .Where(a => a.Status == "rejected")
                    .CountAsync();

                var stats = new
                {
                    totalApprovals,
                    pendingApprovals,
                    completedApprovals,
                    rejectedApprovals,
                    totalUsers = await _context.Users.CountAsync(),
                    totalTemplates = await _context.ApprovalTemplates.CountAsync(),
                    totalApplications = await _context.Applications.CountAsync()
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("recent-approvals")]
        public async Task<ActionResult> GetRecentApprovals([FromQuery] int limit = 5)
        {
            try
            {
                var recentApprovals = await _context.ApprovalRequests
                    .Include(a => a.Application)
                    .Include(a => a.Requester)
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(limit)
                    .Select(a => new
                    {
                        a.Id,
                        a.Title,
                        a.Description,
                        a.Status,
                        a.CurrentStep,
                        a.TotalSteps,
                        a.CreatedAt,
                        a.UpdatedAt,
                        Application = new
                        {
                            a.Application.Id,
                            a.Application.Name
                        },
                        Requester = new
                        {
                            a.Requester.Id,
                            a.Requester.Username,
                            a.Requester.FullName
                        }
                    })
                    .ToListAsync();

                return Ok(recentApprovals);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("my-tasks")]
        public async Task<ActionResult> GetMyTasks([FromQuery] int userId)
        {
            try
            {
                if (userId == 0)
                {
                    return BadRequest(new { error = "User ID is required" });
                }

                var pendingTasks = await _approvalService.GetUserTasksAsync(userId);

                var tasksSummary = new
                {
                    totalTasks = pendingTasks.Count(),
                    tasks = pendingTasks.Take(5).Select(t => new
                    {
                        t.Id,
                        t.RequestId,
                        Request = new
                        {
                            t.Request.Id,
                            t.Request.Title,
                            t.Request.Description,
                            t.Request.CreatedAt
                        },
                        t.StepNumber,
                        t.Status,
                        t.CreatedAt
                    })
                };

                return Ok(tasksSummary);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
