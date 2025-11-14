using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? WebhookUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ApprovalRequest> ApprovalRequests { get; set; } = new List<ApprovalRequest>();
        public virtual ICollection<WebhookLog> WebhookLogs { get; set; } = new List<WebhookLog>();
        public virtual ICollection<UserApplicationPermission> UserPermissions { get; set; } = new List<UserApplicationPermission>();
    }
}