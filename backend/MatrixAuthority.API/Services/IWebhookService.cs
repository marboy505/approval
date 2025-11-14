using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public interface IWebhookService
    {
        Task SendApprovalStatusWebhookAsync(ApprovalRequest approvalRequest);
        Task<bool> TriggerWebhookAsync(string url, object payload, int? requestId = null, int? applicationId = null);
    }
}
