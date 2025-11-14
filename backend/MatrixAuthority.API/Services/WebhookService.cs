using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public class WebhookService : IWebhookService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<WebhookService> _logger;

        public WebhookService(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<WebhookService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task SendApprovalStatusWebhookAsync(ApprovalRequest approvalRequest)
        {
            // Load application to get webhook URL
            var application = await _context.Applications
                .FirstOrDefaultAsync(a => a.Id == approvalRequest.ApplicationId);

            if (application == null || string.IsNullOrEmpty(application.WebhookUrl))
            {
                _logger.LogWarning($"No webhook URL configured for application {approvalRequest.ApplicationId}");
                return;
            }

            // Load all steps for the approval request
            var steps = await _context.ApprovalStepInstances
                .Include(s => s.AssignedApprover)
                .Where(s => s.RequestId == approvalRequest.Id)
                .OrderBy(s => s.StepNumber)
                .Select(s => new
                {
                    s.StepNumber,
                    s.ApproverRole,
                    ApproverName = s.AssignedApprover != null ? s.AssignedApprover.FullName : null,
                    s.Status,
                    s.ApprovedAt,
                    s.Comment
                })
                .ToListAsync();

            // Prepare webhook payload
            var payload = new
            {
                EventType = "approval_status_update",
                Timestamp = DateTime.UtcNow,
                Data = new
                {
                    ApprovalRequestId = approvalRequest.Id,
                    RequestId = approvalRequest.RequestId,
                    ApplicationId = approvalRequest.ApplicationId,
                    Status = approvalRequest.Status,
                    Title = approvalRequest.Title,
                    Description = approvalRequest.Description,
                    CurrentStep = approvalRequest.CurrentStep,
                    TotalSteps = approvalRequest.TotalSteps,
                    CustomData = approvalRequest.Data,
                    Steps = steps,
                    CreatedAt = approvalRequest.CreatedAt,
                    UpdatedAt = approvalRequest.UpdatedAt
                }
            };

            // Send webhook
            await TriggerWebhookAsync(
                application.WebhookUrl,
                payload,
                approvalRequest.Id,
                approvalRequest.ApplicationId
            );
        }

        public async Task<bool> TriggerWebhookAsync(
            string url,
            object payload,
            int? requestId = null,
            int? applicationId = null)
        {
            var webhookLog = new WebhookLog
            {
                RequestId = requestId,
                ApplicationId = applicationId,
                EndpointUrl = url,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(30);

                var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                webhookLog.RequestBody = jsonPayload;

                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);

                webhookLog.ResponseStatus = (int)response.StatusCode;
                webhookLog.ResponseBody = await response.Content.ReadAsStringAsync();

                _context.WebhookLogs.Add(webhookLog);
                await _context.SaveChangesAsync();

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"Webhook sent successfully to {url}");
                    return true;
                }
                else
                {
                    _logger.LogWarning($"Webhook failed with status {response.StatusCode}: {webhookLog.ResponseBody}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending webhook to {url}");

                webhookLog.ResponseStatus = 0;
                webhookLog.ResponseBody = $"Exception: {ex.Message}";

                _context.WebhookLogs.Add(webhookLog);
                await _context.SaveChangesAsync();

                return false;
            }
        }
    }
}
