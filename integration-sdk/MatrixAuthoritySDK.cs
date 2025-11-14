using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MatrixAuthority.SDK
{
    /// <summary>
    /// Matrix Authority Integration SDK
    /// SDK untuk integrasi aplikasi eksternal dengan Matrix Authority Approval System
    /// </summary>
    public class MatrixAuthorityClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly string _apiKey;

        public MatrixAuthorityClient(string baseUrl, string apiKey)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", _apiKey);
        }

        /// <summary>
        /// Membuat approval request baru
        /// </summary>
        /// <param name="request">Data approval request</param>
        /// <returns>Approval request yang telah dibuat</returns>
        public async Task<ApprovalRequestResponse> CreateApprovalRequestAsync(CreateApprovalRequest request)
        {
            var payload = new
            {
                applicationId = request.ApplicationId,
                requestId = request.RequestId,
                title = request.Title,
                description = request.Description,
                templateId = request.TemplateId,
                requesterUserId = request.RequesterUserId,
                data = request.Data
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/approval", content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ApprovalRequestResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        /// <summary>
        /// Mendapatkan status approval request
        /// </summary>
        /// <param name="approvalRequestId">ID approval request</param>
        /// <returns>Detail approval request</returns>
        public async Task<ApprovalRequestResponse> GetApprovalRequestAsync(int approvalRequestId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/approval/{approvalRequestId}");
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ApprovalRequestResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        /// <summary>
        /// Mendapatkan semua approval requests untuk aplikasi tertentu
        /// </summary>
        /// <returns>List approval requests</returns>
        public async Task<ApprovalRequestResponse[]> GetAllApprovalRequestsAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/approval");
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ApprovalRequestResponse[]>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        /// <summary>
        /// Cancel approval request
        /// </summary>
        /// <param name="approvalRequestId">ID approval request</param>
        /// <returns>Approval request yang telah di-cancel</returns>
        public async Task<ApprovalRequestResponse> CancelApprovalRequestAsync(int approvalRequestId)
        {
            var response = await _httpClient.PutAsync($"{_baseUrl}/api/approval/{approvalRequestId}/cancel", null);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ApprovalRequestResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }

    // ==================== REQUEST MODELS ====================

    public class CreateApprovalRequest
    {
        public int ApplicationId { get; set; }
        public string RequestId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? TemplateId { get; set; }
        public int? RequesterUserId { get; set; }
        public object Data { get; set; }
    }

    // ==================== RESPONSE MODELS ====================

    public class ApprovalRequestResponse
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string RequestId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? TemplateId { get; set; }
        public int? RequesterUserId { get; set; }
        public string Status { get; set; }
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public object Data { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // ==================== WEBHOOK PAYLOAD MODEL ====================

    public class ApprovalWebhookPayload
    {
        public string EventType { get; set; }
        public DateTime Timestamp { get; set; }
        public ApprovalWebhookData Data { get; set; }
    }

    public class ApprovalWebhookData
    {
        public int ApprovalRequestId { get; set; }
        public string RequestId { get; set; }
        public int ApplicationId { get; set; }
        public string Status { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public object CustomData { get; set; }
        public ApprovalStepData[] Steps { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ApprovalStepData
    {
        public int StepNumber { get; set; }
        public string ApproverRole { get; set; }
        public string ApproverName { get; set; }
        public string Status { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string Comment { get; set; }
    }
}
