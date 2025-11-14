using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Approval Group - Grup/Komite untuk approval (IT Steering Committee, Budget Committee, dll)
    /// </summary>
    public class ApprovalGroup
    {
        public int Id { get; set; }
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
    }
}
