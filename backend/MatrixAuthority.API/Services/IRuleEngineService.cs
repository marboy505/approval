using MatrixAuthority.API.Models;
using MatrixAuthority.API.Models.DTOs;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// Rule Engine Service - Evaluasi kondisi dan tentukan approver
    /// Mirip dengan Oracle BPM Rule Engine
    /// </summary>
    public interface IRuleEngineService
    {
        /// <summary>
        /// Evaluate payload terhadap semua rules dan return matched rules
        /// </summary>
        Task<List<WorkflowRule>> EvaluateRulesAsync(
            int applicationId,
            string transactionType,
            Dictionary<string, object> payload
        );

        /// <summary>
        /// Check apakah single condition terpenuhi
        /// </summary>
        bool EvaluateCondition(RuleCondition condition, Dictionary<string, object> payload);

        /// <summary>
        /// Generate approval steps dari matched rules
        /// </summary>
        Task<List<ApprovalStepInstance>> GenerateApprovalStepsAsync(
            int requestId,
            List<WorkflowRule> matchedRules,
            int requesterId
        );
    }
}
