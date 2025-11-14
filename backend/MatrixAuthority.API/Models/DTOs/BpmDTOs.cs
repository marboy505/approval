namespace MatrixAuthority.API.Models.DTOs
{
    public class StartWorkflowRequest
    {
        public int ApplicationId { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public int RequesterUserId { get; set; }
        public Dictionary<string, object> Payload { get; set; } = new();
    }

    public class SubmitDecisionRequest
    {
        public int UserId { get; set; }
        public string Action { get; set; } = string.Empty; // APPROVE or REJECT
        public string? Comment { get; set; }
    }

    public class CancelRequestRequest
    {
        public int UserId { get; set; }
    }
}
