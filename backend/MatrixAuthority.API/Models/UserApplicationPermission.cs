using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class UserApplicationPermission
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? ApplicationId { get; set; }
        public string? PermissionLevel { get; set; } // viewer, approver, admin
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual Application? Application { get; set; }
    }
}