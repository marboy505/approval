using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class ApprovalRequest
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string RequestId { get; set; } = string.Empty; // ID from the requesting application
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? TemplateId { get; set; }
        public int? RequesterUserId { get; set; }
        public string Status { get; set; } = "pending"; // pending, approved, rejected, cancelled
        public int CurrentStep { get; set; } = 1;
        public int TotalSteps { get; set; } = 0;
        public string? Data { get; set; } // Additional data specific to the approval request (stored as JSON string)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Application? Application { get; set; }
        public virtual ApprovalTemplate? Template { get; set; }
        public virtual User? Requester { get; set; }
        public virtual ICollection<ApprovalStepInstance> Steps { get; set; } = new List<ApprovalStepInstance>();
        public virtual ICollection<WebhookLog> WebhookLogs { get; set; } = new List<WebhookLog>();
    }
}