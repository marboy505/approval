using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using MatrixAuthority.API.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// Rule Engine Service Implementation
    /// Ini adalah "otak" dari BPM system yang mengevaluasi rules dan generate approval steps
    /// </summary>
    public class RuleEngineService : IRuleEngineService
    {
        private readonly ApplicationDbContext _context;

        public RuleEngineService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Evaluate payload terhadap workflow rules
        /// </summary>
        public async Task<List<WorkflowRule>> EvaluateRulesAsync(
            int applicationId,
            string transactionType,
            Dictionary<string, object> payload)
        {
            // Get all active rules untuk application dan transaction type ini
            var rules = await _context.WorkflowRules
                .Where(r => r.ApplicationId == applicationId
                         && r.TransactionType == transactionType
                         && r.IsActive)
                .OrderBy(r => r.Priority)
                .ToListAsync();

            var matchedRules = new List<WorkflowRule>();

            foreach (var rule in rules)
            {
                try
                {
                    var condition = JsonSerializer.Deserialize<RuleCondition>(rule.Conditions);
                    if (condition != null && EvaluateCondition(condition, payload))
                    {
                        matchedRules.Add(rule);
                    }
                }
                catch (Exception ex)
                {
                    // Log error tapi continue evaluasi rules lainnya
                    Console.WriteLine($"Error evaluating rule {rule.Id}: {ex.Message}");
                }
            }

            return matchedRules;
        }

        /// <summary>
        /// Evaluate single condition
        /// </summary>
        public bool EvaluateCondition(RuleCondition condition, Dictionary<string, object> payload)
        {
            if (!payload.ContainsKey(condition.Field))
            {
                return false; // Field tidak ada di payload
            }

            var payloadValue = payload[condition.Field];
            var conditionValue = condition.Value;

            switch (condition.Operator.ToUpper())
            {
                case ">":
                    return CompareNumeric(payloadValue, conditionValue) > 0;

                case "<":
                    return CompareNumeric(payloadValue, conditionValue) < 0;

                case ">=":
                    return CompareNumeric(payloadValue, conditionValue) >= 0;

                case "<=":
                    return CompareNumeric(payloadValue, conditionValue) <= 0;

                case "==":
                case "EQUALS":
                    return payloadValue?.ToString() == conditionValue?.ToString();

                case "!=":
                case "NOT_EQUALS":
                    return payloadValue?.ToString() != conditionValue?.ToString();

                case "IN":
                    if (conditionValue is JsonElement jsonArray && jsonArray.ValueKind == JsonValueKind.Array)
                    {
                        var values = jsonArray.EnumerateArray().Select(e => e.ToString()).ToList();
                        return values.Contains(payloadValue?.ToString() ?? "");
                    }
                    return false;

                case "NOT_IN":
                    if (conditionValue is JsonElement jsonArray2 && jsonArray2.ValueKind == JsonValueKind.Array)
                    {
                        var values = jsonArray2.EnumerateArray().Select(e => e.ToString()).ToList();
                        return !values.Contains(payloadValue?.ToString() ?? "");
                    }
                    return false;

                case "CONTAINS":
                    return payloadValue?.ToString()?.Contains(conditionValue?.ToString() ?? "") ?? false;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Helper untuk compare numeric values
        /// </summary>
        private int CompareNumeric(object? value1, object? value2)
        {
            if (value1 == null || value2 == null) return 0;

            double num1 = Convert.ToDouble(value1);
            double num2 = 0;

            // Handle JsonElement for value2
            if (value2 is JsonElement jsonElement)
            {
                num2 = jsonElement.GetDouble();
            }
            else
            {
                num2 = Convert.ToDouble(value2);
            }

            return num1.CompareTo(num2);
        }

        /// <summary>
        /// Generate approval steps dari matched rules
        /// </summary>
        public async Task<List<ApprovalStepInstance>> GenerateApprovalStepsAsync(
            int requestId,
            List<WorkflowRule> matchedRules,
            int requesterId)
        {
            var steps = new List<ApprovalStepInstance>();
            int stepNumber = 1;

            foreach (var rule in matchedRules)
            {
                try
                {
                    var actionDetails = JsonSerializer.Deserialize<RuleActionDetails>(rule.ActionDetails);
                    if (actionDetails == null) continue;

                    var status = stepNumber == 1 ? "pending" : "waiting";

                    switch (actionDetails.Type.ToUpper())
                    {
                        case "SUPERVISORY":
                            // Get manager(s) dari requester
                            var supervisorySteps = await GenerateSupervisoryStepsAsync(
                                requestId,
                                stepNumber,
                                requesterId,
                                actionDetails.Levels ?? 1,
                                status);
                            steps.AddRange(supervisorySteps);
                            stepNumber += supervisorySteps.Count;
                            break;

                        case "ROLE":
                            // Get semua user dengan role tertentu
                            if (!string.IsNullOrEmpty(actionDetails.RoleCode))
                            {
                                var roleSteps = await GenerateRoleStepsAsync(
                                    requestId,
                                    stepNumber,
                                    actionDetails.RoleCode,
                                    status);
                                steps.AddRange(roleSteps);
                                stepNumber += roleSteps.Count;
                            }
                            break;

                        case "GROUP":
                            // Get semua member dari group
                            if (!string.IsNullOrEmpty(actionDetails.GroupCode))
                            {
                                var groupSteps = await GenerateGroupStepsAsync(
                                    requestId,
                                    stepNumber,
                                    actionDetails.GroupCode,
                                    status);
                                steps.AddRange(groupSteps);
                                stepNumber += groupSteps.Count;
                            }
                            break;

                        case "USER":
                            // Specific user
                            if (actionDetails.UserId.HasValue)
                            {
                                steps.Add(new ApprovalStepInstance
                                {
                                    RequestId = requestId,
                                    StepNumber = stepNumber++,
                                    ApproverRole = "USER",
                                    ApproverUserId = actionDetails.UserId.Value,
                                    Status = status,
                                    Required = true,
                                    IsParallel = false,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error generating steps for rule {rule.Id}: {ex.Message}");
                }
            }

            return steps;
        }

        /// <summary>
        /// Generate supervisory approval steps (manager hierarchy)
        /// </summary>
        private async Task<List<ApprovalStepInstance>> GenerateSupervisoryStepsAsync(
            int requestId,
            int startStepNumber,
            int requesterId,
            int levels,
            string initialStatus)
        {
            var steps = new List<ApprovalStepInstance>();
            var currentUserId = requesterId;
            var stepNumber = startStepNumber;

            for (int i = 0; i < levels; i++)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == currentUserId);

                if (user == null || !user.ManagerId.HasValue)
                {
                    break; // No more managers in hierarchy
                }

                var status = i == 0 ? initialStatus : "waiting";

                steps.Add(new ApprovalStepInstance
                {
                    RequestId = requestId,
                    StepNumber = stepNumber++,
                    ApproverRole = "SUPERVISORY",
                    ApproverUserId = user.ManagerId.Value,
                    Status = status,
                    Required = true,
                    IsParallel = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

                currentUserId = user.ManagerId.Value;
            }

            return steps;
        }

        /// <summary>
        /// Generate role-based approval steps
        /// </summary>
        private async Task<List<ApprovalStepInstance>> GenerateRoleStepsAsync(
            int requestId,
            int stepNumber,
            string roleCode,
            string status)
        {
            var steps = new List<ApprovalStepInstance>();

            // Get role
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleCode == roleCode && r.IsActive);

            if (role == null) return steps;

            // Get all users with this role
            var users = await _context.UserRoles
                .Where(ur => ur.RoleId == role.Id)
                .Select(ur => ur.UserId)
                .ToListAsync();

            // Create parallel approval steps (any user dengan role ini bisa approve)
            foreach (var userId in users)
            {
                steps.Add(new ApprovalStepInstance
                {
                    RequestId = requestId,
                    StepNumber = stepNumber,
                    ApproverRole = roleCode,
                    ApproverUserId = userId,
                    Status = status,
                    Required = true,
                    IsParallel = true, // Parallel: any one dari role ini bisa approve
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            return steps;
        }

        /// <summary>
        /// Generate group-based approval steps
        /// </summary>
        private async Task<List<ApprovalStepInstance>> GenerateGroupStepsAsync(
            int requestId,
            int stepNumber,
            string groupCode,
            string status)
        {
            var steps = new List<ApprovalStepInstance>();

            // Get group
            var group = await _context.ApprovalGroups
                .FirstOrDefaultAsync(g => g.GroupCode == groupCode && g.IsActive);

            if (group == null) return steps;

            // Get all members
            var members = await _context.GroupMembers
                .Where(gm => gm.GroupId == group.Id)
                .Select(gm => gm.UserId)
                .ToListAsync();

            // Create parallel approval steps (any member bisa approve)
            foreach (var userId in members)
            {
                steps.Add(new ApprovalStepInstance
                {
                    RequestId = requestId,
                    StepNumber = stepNumber,
                    ApproverRole = groupCode,
                    ApproverUserId = userId,
                    Status = status,
                    Required = true,
                    IsParallel = true, // Parallel: any one dari group ini bisa approve
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            return steps;
        }
    }
}
