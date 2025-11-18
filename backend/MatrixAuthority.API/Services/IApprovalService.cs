namespace MatrixAuthority.API.Services
{
    public interface IApprovalService
    {
        Task<Models.ApprovalRequest> CreateApprovalRequestAsync(Models.ApprovalRequest approvalRequest);
        Task<Models.ApprovalRequest?> GetApprovalRequestByIdAsync(int id);
        Task<IEnumerable<Models.ApprovalRequest>> GetAllApprovalRequestsAsync();
        Task<IEnumerable<Models.ApprovalRequest>> GetAllApprovalRequestsAsync(int userId); // User-filtered version
        Task<IEnumerable<Models.ApprovalRequest>> GetMyRequestsAsync(int userId); // User's own requests
        Task<Models.ApprovalStepInstance> ApproveStepAsync(int requestId, int stepId, int userId, string? comment = null);
        Task<Models.ApprovalStepInstance> RejectStepAsync(int requestId, int stepId, int userId, string? comment = null);
        Task<Models.ApprovalRequest> CancelRequestAsync(int id, int userId);
        Task<IEnumerable<Models.ApprovalRequest>> GetApprovalsForUserAsync(int userId);
        Task<IEnumerable<Models.ApprovalStepInstance>> GetApprovalStepsAsync(int requestId);
        Task<IEnumerable<Models.ApprovalStepInstance>> GetUserTasksAsync(int userId);
    }
}