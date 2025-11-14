using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// BPM Service Implementation
    /// Core orchestrator untuk dynamic approval workflow
    /// </summary>
    public class BpmService : IBpmService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRuleEngineService _ruleEngine;
        private readonly IWebhookService _webhookService;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;

        public BpmService(
            ApplicationDbContext context,
            IRuleEngineService ruleEngine,
            IWebhookService webhookService,
            INotificationService notificationService,
            IEmailService emailService)
        {
            _context = context;
            _ruleEngine = ruleEngine;
            _webhookService = webhookService;
            _notificationService = notificationService;
            _emailService = emailService;
        }

        /// <summary>
        /// Start Workflow - Entry point untuk approval process
        /// Ini mirip dengan POST /api/v1/approvals/start di artikel
        /// </summary>
        public async Task<ApprovalRequest> StartWorkflowAsync(
            int applicationId,
            string transactionType,
            string transactionId,
            int requesterUserId,
            Dictionary<string, object> payload)
        {
            // 1. Create approval request header
            var request = new ApprovalRequest
            {
                ApplicationId = applicationId,
                RequestId = transactionId,
                Title = $"{transactionType} - {transactionId}",
                Description = $"Approval request untuk {transactionType}",
                TemplateId = null, // BPM mode tidak pakai template
                RequesterUserId = requesterUserId,
                Status = "pending",
                Data = System.Text.Json.JsonSerializer.Serialize(payload),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ApprovalRequests.Add(request);
            await _context.SaveChangesAsync();

            // 2. Evaluate workflow rules
            var matchedRules = await _ruleEngine.EvaluateRulesAsync(
                applicationId,
                transactionType,
                payload);

            if (matchedRules.Count == 0)
            {
                // Tidak ada rule yang match, auto-approve
                request.Status = "approved";
                request.TotalSteps = 0;
                request.CurrentStep = 0;
                await _context.SaveChangesAsync();

                // Send webhook notification
                await _webhookService.SendApprovalStatusWebhookAsync(request);

                return request;
            }

            // 3. Generate approval steps dari matched rules
            var steps = await _ruleEngine.GenerateApprovalStepsAsync(
                request.Id,
                matchedRules,
                requesterUserId);

            if (steps.Count == 0)
            {
                // Tidak bisa generate steps, auto-approve
                request.Status = "approved";
                request.TotalSteps = 0;
                request.CurrentStep = 0;
                await _context.SaveChangesAsync();

                await _webhookService.SendApprovalStatusWebhookAsync(request);
                return request;
            }

            // 4. Save steps ke database
            _context.ApprovalStepInstances.AddRange(steps);
            await _context.SaveChangesAsync();

            // 5. Update request dengan total steps
            request.TotalSteps = steps.Select(s => s.StepNumber).Distinct().Count();
            request.CurrentStep = 1;
            await _context.SaveChangesAsync();

            // 6. Send notifications ke approver pertama
            var firstSteps = steps.Where(s => s.StepNumber == 1 && s.Status == "pending").ToList();
            foreach (var firstStep in firstSteps)
            {
                if (firstStep.ApproverUserId.HasValue)
                {
                    // Send in-app notification
                    await _notificationService.NotifyTaskAssignedAsync(firstStep.ApproverUserId.Value, firstStep);

                    // Send email notification
                    var approver = await _context.Users.FindAsync(firstStep.ApproverUserId.Value);
                    var requester = await _context.Users.FindAsync(requesterUserId);
                    if (approver != null && requester != null)
                    {
                        await _emailService.SendTaskAssignmentEmailAsync(
                            approver.Email,
                            approver.FullName,
                            request.Title,
                            requester.FullName,
                            firstStep.Id);
                    }
                }
            }

            return request;
        }

        /// <summary>
        /// Submit Decision - User approve atau reject step
        /// </summary>
        public async Task<ApprovalStepInstance> SubmitDecisionAsync(
            int stepId,
            int userId,
            string action,
            string? comment = null)
        {
            // 1. Get step
            var step = await _context.ApprovalStepInstances
                .Include(s => s.Request)
                .FirstOrDefaultAsync(s => s.Id == stepId);

            if (step == null)
            {
                throw new Exception($"Step {stepId} not found");
            }

            if (step.Status != "pending")
            {
                throw new Exception($"Step already processed with status: {step.Status}");
            }

            // 2. Update step
            step.Status = action.ToUpper() == "APPROVE" ? "approved" : "rejected";
            step.ApprovedById = userId;
            step.ApprovedAt = DateTime.UtcNow;
            step.Comment = comment;
            step.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // 3. Handle parallel steps
            if (step.IsParallel)
            {
                // Jika parallel, mark semua step dengan step_number yang sama sebagai "skipped"
                var parallelSteps = await _context.ApprovalStepInstances
                    .Where(s => s.RequestId == step.RequestId &&
                               s.StepNumber == step.StepNumber &&
                               s.Id != step.Id &&
                               s.Status == "pending")
                    .ToListAsync();

                foreach (var parallelStep in parallelSteps)
                {
                    parallelStep.Status = "skipped";
                    parallelStep.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
            }

            // 4. Process request based on action
            if (action.ToUpper() == "REJECT")
            {
                // Reject: mark entire request as rejected
                step.Request!.Status = "rejected";
                step.Request.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Send webhook
                await _webhookService.SendApprovalStatusWebhookAsync(step.Request);

                // Send notification to requester
                if (step.Request.RequesterUserId.HasValue)
                {
                    await _notificationService.NotifyRequestStatusChangeAsync(step.Request.RequesterUserId.Value, step.Request);

                    var requester = await _context.Users.FindAsync(step.Request.RequesterUserId.Value);
                    if (requester != null)
                    {
                        await _emailService.SendApprovalStatusEmailAsync(
                            requester.Email,
                            requester.FullName,
                            step.Request.Title,
                            "rejected",
                            step.Request.Id);
                    }
                }
            }
            else
            {
                // Approve: check if there are more steps
                await ProcessNextStepAsync(step.Request!);
            }

            return step;
        }

        /// <summary>
        /// Process next step atau complete request
        /// </summary>
        private async Task ProcessNextStepAsync(ApprovalRequest request)
        {
            var currentStepNumber = request.CurrentStep;

            // Check if ada next step
            var nextSteps = await _context.ApprovalStepInstances
                .Where(s => s.RequestId == request.Id &&
                           s.StepNumber == currentStepNumber + 1 &&
                           s.Status == "waiting")
                .ToListAsync();

            if (nextSteps.Any())
            {
                // Ada next step, activate it
                foreach (var nextStep in nextSteps)
                {
                    nextStep.Status = "pending";
                    nextStep.UpdatedAt = DateTime.UtcNow;
                }

                request.CurrentStep++;
                request.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Send notification ke next approvers
                foreach (var nextStep in nextSteps)
                {
                    if (nextStep.ApproverUserId.HasValue)
                    {
                        await _notificationService.NotifyTaskAssignedAsync(nextStep.ApproverUserId.Value, nextStep);

                        var approver = await _context.Users.FindAsync(nextStep.ApproverUserId.Value);
                        var requester = await _context.Users.FindAsync(request.RequesterUserId);
                        if (approver != null && requester != null)
                        {
                            await _emailService.SendTaskAssignmentEmailAsync(
                                approver.Email,
                                approver.FullName,
                                request.Title,
                                requester.FullName,
                                nextStep.Id);
                        }
                    }
                }
            }
            else
            {
                // Tidak ada next step, check if all required steps approved
                var allSteps = await _context.ApprovalStepInstances
                    .Where(s => s.RequestId == request.Id)
                    .ToListAsync();

                var requiredSteps = allSteps.Where(s => s.Required).ToList();
                var allApproved = requiredSteps.All(s => s.Status == "approved" || s.Status == "skipped");

                if (allApproved)
                {
                    // All approved, complete request
                    request.Status = "approved";
                    request.CurrentStep = request.TotalSteps;
                    request.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    // Send webhook
                    await _webhookService.SendApprovalStatusWebhookAsync(request);

                    // Send notification to requester
                    if (request.RequesterUserId.HasValue)
                    {
                        await _notificationService.NotifyRequestStatusChangeAsync(request.RequesterUserId.Value, request);

                        var requester = await _context.Users.FindAsync(request.RequesterUserId.Value);
                        if (requester != null)
                        {
                            await _emailService.SendApprovalStatusEmailAsync(
                                requester.Email,
                                requester.FullName,
                                request.Title,
                                "approved",
                                request.Id);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Get approval history/audit trail
        /// </summary>
        public async Task<List<ApprovalStepInstance>> GetApprovalHistoryAsync(int requestId)
        {
            return await _context.ApprovalStepInstances
                .Include(s => s.AssignedApprover)
                .Include(s => s.Approver)
                .Where(s => s.RequestId == requestId)
                .OrderBy(s => s.StepNumber)
                .ThenBy(s => s.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Cancel approval request
        /// </summary>
        public async Task<ApprovalRequest> CancelRequestAsync(int requestId, int userId)
        {
            var request = await _context.ApprovalRequests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
            {
                throw new Exception($"Request {requestId} not found");
            }

            if (request.RequesterUserId != userId)
            {
                throw new UnauthorizedAccessException("Only requester can cancel the request");
            }

            if (request.Status == "approved" || request.Status == "rejected")
            {
                throw new Exception("Cannot cancel already processed request");
            }

            request.Status = "cancelled";
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Send webhook
            await _webhookService.SendApprovalStatusWebhookAsync(request);

            return request;
        }
    }
}
