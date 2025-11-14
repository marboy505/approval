using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class ApprovalTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public int? CreatedById { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User? Creator { get; set; }
        public virtual ICollection<ApprovalTemplateStep> Steps { get; set; } = new List<ApprovalTemplateStep>();
        public virtual ICollection<ApprovalRequest> Requests { get; set; } = new List<ApprovalRequest>();
    }
}