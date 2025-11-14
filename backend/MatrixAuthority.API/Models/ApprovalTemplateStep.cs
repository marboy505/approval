using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class ApprovalTemplateStep
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public int StepNumber { get; set; }
        public string ApproverRole { get; set; } = string.Empty;
        public int? ApproverUserId { get; set; }
        public bool Required { get; set; } = true;
        public bool IsParallel { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApprovalTemplate? Template { get; set; }
        public virtual User? AssignedApprover { get; set; }
    }
}