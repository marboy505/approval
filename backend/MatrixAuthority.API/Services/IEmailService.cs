namespace MatrixAuthority.API.Services
{
    public interface IEmailService
    {
        /// <summary>
        /// Send email notification
        /// </summary>
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, int? relatedUserId = null, string? relatedEntityType = null, int? relatedEntityId = null);

        /// <summary>
        /// Send task assignment email
        /// </summary>
        Task SendTaskAssignmentEmailAsync(string toEmail, string approverName, string requestTitle, string requesterName, int stepId);

        /// <summary>
        /// Send approval status change email
        /// </summary>
        Task SendApprovalStatusEmailAsync(string toEmail, string requesterName, string requestTitle, string status, int requestId);
    }
}
