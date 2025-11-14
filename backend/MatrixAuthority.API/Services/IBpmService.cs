using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// BPM Service - Handle dynamic workflow approval (Oracle BPM style)
    /// </summary>
    public interface IBpmService
    {
        /// <summary>
        /// Start workflow dengan dynamic rule evaluation
        /// </summary>
        Task<ApprovalRequest> StartWorkflowAsync(
            int applicationId,
            string transactionType,
            string transactionId,
            int requesterUserId,
            Dictionary<string, object> payload
        );

        /// <summary>
        /// Submit decision (Approve/Reject) untuk approval step
        /// </summary>
        Task<ApprovalStepInstance> SubmitDecisionAsync(
            int stepId,
            int userId,
            string action, // "APPROVE" or "REJECT"
            string? comment = null
        );

        /// <summary>
        /// Get approval history/audit trail untuk request
        /// </summary>
        Task<List<ApprovalStepInstance>> GetApprovalHistoryAsync(int requestId);

        /// <summary>
        /// Cancel approval request
        /// </summary>
        Task<ApprovalRequest> CancelRequestAsync(int requestId, int userId);
    }
}
