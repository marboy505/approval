using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebhookService _webhookService;

        public ApprovalService(ApplicationDbContext context, IWebhookService webhookService)
        {
            _context = context;
            _webhookService = webhookService;
        }

        public async Task<ApprovalRequest> CreateApprovalRequestAsync(ApprovalRequest approvalRequest)
        {
            _context.ApprovalRequests.Add(approvalRequest);
            await _context.SaveChangesAsync();

            // Create approval step instances based on the template
            if (approvalRequest.TemplateId.HasValue)
            {
                await CreateApprovalStepsFromTemplateAsync(approvalRequest.Id, approvalRequest.TemplateId.Value);
                
                // Update total steps count
                var stepCount = await _context.ApprovalStepInstances
                    .CountAsync(s => s.RequestId == approvalRequest.Id);
                approvalRequest.TotalSteps = stepCount;
                await _context.SaveChangesAsync();
            }

            return approvalRequest;
        }

        public async Task<ApprovalRequest?> GetApprovalRequestByIdAsync(int id)
        {
            return await _context.ApprovalRequests
                .Include(ar => ar.Application)
                .Include(ar => ar.Requester)
                .Include(ar => ar.Template)
                .Include(ar => ar.Steps)
                    .ThenInclude(s => s.AssignedApprover)
                .FirstOrDefaultAsync(ar => ar.Id == id);
        }

        public async Task<IEnumerable<ApprovalRequest>> GetAllApprovalRequestsAsync()
        {
            // For backward compatibility - returns all (admin only should use this)
            return await _context.ApprovalRequests
                .Include(ar => ar.Application)
                .Include(ar => ar.Requester)
                .Include(ar => ar.Template)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApprovalRequest>> GetAllApprovalRequestsAsync(int userId)
        {
            // Get user to check if admin
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new List<ApprovalRequest>();
            }

            // Check if user is administrator
            bool isAdmin = user.Username.ToLower() == "admin" ||
                           user.Id == 1 ||
                           user.UserRoles.Any(ur => ur.Role != null &&
                                                   (ur.Role.RoleCode == "SUPER_ADMIN" ||
                                                    ur.Role.RoleCode == "SYS_ADMIN"));

            // If admin, return all requests
            if (isAdmin)
            {
                return await _context.ApprovalRequests
                    .Include(ar => ar.Application)
                    .Include(ar => ar.Requester)
                    .Include(ar => ar.Template)
                    .OrderByDescending(ar => ar.CreatedAt)
                    .ToListAsync();
            }

            // For regular users, return only their own requests
            return await _context.ApprovalRequests
                .Include(ar => ar.Application)
                .Include(ar => ar.Requester)
                .Include(ar => ar.Template)
                .Where(ar => ar.RequesterUserId == userId)
                .OrderByDescending(ar => ar.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApprovalRequest>> GetMyRequestsAsync(int userId)
        {
            // Return only requests created by this user
            return await _context.ApprovalRequests
                .Include(ar => ar.Application)
                .Include(ar => ar.Requester)
                .Include(ar => ar.Template)
                .Include(ar => ar.Steps)
                    .ThenInclude(s => s.AssignedApprover)
                .Where(ar => ar.RequesterUserId == userId)
                .OrderByDescending(ar => ar.CreatedAt)
                .ToListAsync();
        }

        public async Task<ApprovalStepInstance> ApproveStepAsync(int requestId, int stepId, int userId, string? comment = null)
        {
            var stepInstance = await _context.ApprovalStepInstances
                .FirstOrDefaultAsync(s => s.Id == stepId && s.RequestId == requestId);

            if (stepInstance == null)
            {
                throw new ArgumentException("Approval step not found");
            }

            // In a real implementation, you would check if the user is authorized to approve this step
            // For now, we'll assume authorization has been checked by the controller

            stepInstance.Status = "approved";
            stepInstance.ApprovedById = userId;
            stepInstance.ApprovedAt = DateTime.UtcNow;
            stepInstance.Comment = comment;

            await _context.SaveChangesAsync();

            // Update the approval request status if needed
            await UpdateApprovalRequestStatusAsync(requestId);

            // Send webhook notification
            var approvalRequest = await GetApprovalRequestByIdAsync(requestId);
            if (approvalRequest != null)
            {
                await _webhookService.SendApprovalStatusWebhookAsync(approvalRequest);
            }

            return stepInstance;
        }

        public async Task<ApprovalStepInstance> RejectStepAsync(int requestId, int stepId, int userId, string? comment = null)
        {
            var stepInstance = await _context.ApprovalStepInstances
                .FirstOrDefaultAsync(s => s.Id == stepId && s.RequestId == requestId);

            if (stepInstance == null)
            {
                throw new ArgumentException("Approval step not found");
            }

            // In a real implementation, you would check if the user is authorized to approve this step
            // For now, we'll assume authorization has been checked by the controller

            stepInstance.Status = "rejected";
            stepInstance.ApprovedById = userId;
            stepInstance.ApprovedAt = DateTime.UtcNow;
            stepInstance.Comment = comment;

            await _context.SaveChangesAsync();

            // Update the approval request status to rejected
            var approvalRequest = await _context.ApprovalRequests
                .FirstOrDefaultAsync(ar => ar.Id == requestId);
            
            if (approvalRequest != null)
            {
                approvalRequest.Status = "rejected";
                await _context.SaveChangesAsync();

                // Send webhook notification
                await _webhookService.SendApprovalStatusWebhookAsync(approvalRequest);
            }

            return stepInstance;
        }

        public async Task<ApprovalRequest> CancelRequestAsync(int id, int userId)
        {
            var approvalRequest = await _context.ApprovalRequests
                .FirstOrDefaultAsync(ar => ar.Id == id);

            if (approvalRequest == null)
            {
                throw new ArgumentException("Approval request not found");
            }

            // Only the requester can cancel the request
            if (approvalRequest.RequesterUserId != userId)
            {
                throw new UnauthorizedAccessException("Only the requester can cancel this request");
            }

            // Cannot cancel if already approved/rejected
            if (new[] { "approved", "rejected" }.Contains(approvalRequest.Status))
            {
                throw new InvalidOperationException("Cannot cancel an approval that is already processed");
            }

            approvalRequest.Status = "cancelled";
            await _context.SaveChangesAsync();

            // Send webhook notification
            await _webhookService.SendApprovalStatusWebhookAsync(approvalRequest);

            return approvalRequest;
        }

        public async Task<IEnumerable<ApprovalRequest>> GetApprovalsForUserAsync(int userId)
        {
            var stepInstances = await _context.ApprovalStepInstances
                .Include(s => s.Request)
                    .ThenInclude(r => r.Application)
                .Include(s => s.Request)
                    .ThenInclude(r => r.Requester)
                .Include(s => s.Request)
                    .ThenInclude(r => r.Template)
                .Where(s => s.ApproverUserId == userId && s.Status == "pending")
                .ToListAsync();

            return stepInstances.Where(s => s.Request != null).Select(s => s.Request).Distinct();
        }

        public async Task<IEnumerable<ApprovalStepInstance>> GetApprovalStepsAsync(int requestId)
        {
            return await _context.ApprovalStepInstances
                .Include(s => s.AssignedApprover)
                .Where(s => s.RequestId == requestId)
                .OrderBy(s => s.StepNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApprovalStepInstance>> GetUserTasksAsync(int userId)
        {
            return await _context.ApprovalStepInstances
                .Include(s => s.Request)
                    .ThenInclude(r => r.Application)
                .Include(s => s.Request)
                    .ThenInclude(r => r.Requester)
                .Where(s => s.ApproverUserId == userId && s.Status == "pending")
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        // Helper methods
        private async Task CreateApprovalStepsFromTemplateAsync(int requestId, int templateId)
        {
            var templateSteps = await _context.ApprovalTemplateSteps
                .Where(ts => ts.TemplateId == templateId)
                .OrderBy(ts => ts.StepNumber)
                .ToListAsync();

            foreach (var step in templateSteps)
            {
                var stepInstance = new ApprovalStepInstance
                {
                    RequestId = requestId,
                    StepNumber = step.StepNumber,
                    ApproverRole = step.ApproverRole,
                    ApproverUserId = step.ApproverUserId,
                    Status = "pending",
                    Required = step.Required,
                    IsParallel = step.IsParallel,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ApprovalStepInstances.Add(stepInstance);
            }

            await _context.SaveChangesAsync();
        }

        private async Task UpdateApprovalRequestStatusAsync(int requestId)
        {
            var approvalRequest = await _context.ApprovalRequests
                .FirstOrDefaultAsync(ar => ar.Id == requestId);

            if (approvalRequest == null)
            {
                return;
            }

            // Get all steps for this request
            var allSteps = await _context.ApprovalStepInstances
                .Where(s => s.RequestId == requestId)
                .OrderBy(s => s.StepNumber)
                .ToListAsync();

            // GROUP STEPS BY STEP NUMBER (for parallel approvals)
            var stepGroups = allSteps.GroupBy(s => s.StepNumber).OrderBy(g => g.Key);

            bool allRequiredStepsApproved = true;

            foreach (var group in stepGroups)
            {
                var stepsInGroup = group.ToList();
                var requiredStepsInGroup = stepsInGroup.Where(s => s.Required).ToList();

                if (requiredStepsInGroup.Any())
                {
                    // Check if parallel approval logic applies
                    var isParallelGroup = stepsInGroup.Any(s => s.IsParallel);

                    if (isParallelGroup)
                    {
                        // For parallel steps: ALL required steps in this group must be approved
                        var allGroupStepsApproved = requiredStepsInGroup.All(s => s.Status == "approved");

                        if (!allGroupStepsApproved)
                        {
                            allRequiredStepsApproved = false;
                            break;
                        }
                    }
                    else
                    {
                        // For sequential steps: check if any required step is not approved
                        var anyRequiredNotApproved = requiredStepsInGroup.Any(s => s.Status != "approved");

                        if (anyRequiredNotApproved)
                        {
                            allRequiredStepsApproved = false;
                            break;
                        }
                    }
                }
            }

            // Update approval request status
            if (allRequiredStepsApproved)
            {
                approvalRequest.Status = "approved";
            }

            // Update current step number based on the first pending step
            var firstPendingStep = allSteps
                .Where(s => s.Status == "pending")
                .OrderBy(s => s.StepNumber)
                .FirstOrDefault();

            if (firstPendingStep != null)
            {
                approvalRequest.CurrentStep = firstPendingStep.StepNumber;
            }
            else
            {
                // If no pending steps, update to the total steps
                approvalRequest.CurrentStep = approvalRequest.TotalSteps;
            }

            await _context.SaveChangesAsync();
        }
    }
}