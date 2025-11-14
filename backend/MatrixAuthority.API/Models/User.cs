using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MatrixAuthority.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }

        /// <summary>
        /// Manager ID untuk Supervisory Hierarchy (BPM Feature)
        /// </summary>
        public int? ManagerId { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [JsonIgnore]
        public virtual User? Manager { get; set; }

        [JsonIgnore]
        public virtual ICollection<User> Subordinates { get; set; } = new List<User>();

        [JsonIgnore]
        public virtual ICollection<ApprovalTemplate> CreatedApprovalTemplates { get; set; } = new List<ApprovalTemplate>();

        [JsonIgnore]
        public virtual ICollection<ApprovalRequest> RequestedApprovals { get; set; } = new List<ApprovalRequest>();

        [JsonIgnore]
        public virtual ICollection<ApprovalStepInstance> ApprovedSteps { get; set; } = new List<ApprovalStepInstance>();

        [JsonIgnore]
        public virtual ICollection<ApprovalStepInstance> ApprovalSteps { get; set; } = new List<ApprovalStepInstance>();

        [JsonIgnore]
        public virtual ICollection<UserApplicationPermission> Permissions { get; set; } = new List<UserApplicationPermission>();

        // BPM Features
        [JsonIgnore]
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        [JsonIgnore]
        public virtual ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    }
}