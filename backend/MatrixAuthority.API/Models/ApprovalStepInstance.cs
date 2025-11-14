using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class ApprovalStepInstance
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int StepNumber { get; set; }
        public int? ApproverUserId { get; set; }
        public string? ApproverRole { get; set; }
        public string Status { get; set; } = "pending"; // pending, approved, rejected, skipped
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? Comment { get; set; }
        public bool Required { get; set; } = true;
        public bool IsParallel { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApprovalRequest? Request { get; set; }
        public virtual User? Approver { get; set; }
        public virtual User? AssignedApprover { get; set; }
    }
}