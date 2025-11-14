using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Role - Jabatan/Peran user (Manager, Director, Finance Staff, dll)
    /// </summary>
    public class Role
    {
        public int Id { get; set; }
        public string RoleCode { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
