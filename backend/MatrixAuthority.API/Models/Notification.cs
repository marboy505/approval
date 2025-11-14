using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// In-App Notification - Notification yang ditampilkan di aplikasi
    /// </summary>
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Message { get; set; }

        /// <summary>
        /// Type: task_assigned, task_approved, task_rejected, request_completed
        /// </summary>
        public string Type { get; set; } = "info";

        /// <summary>
        /// Related entity type (ApprovalRequest, ApprovalStepInstance)
        /// </summary>
        public string? RelatedEntityType { get; set; }

        /// <summary>
        /// Related entity ID
        /// </summary>
        public int? RelatedEntityId { get; set; }

        /// <summary>
        /// Is notification read
        /// </summary>
        public bool IsRead { get; set; } = false;

        public DateTime? ReadAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User? User { get; set; }
    }
}
