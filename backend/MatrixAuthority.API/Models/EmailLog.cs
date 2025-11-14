using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Email Log - Log pengiriman email notifications
    /// </summary>
    public class EmailLog
    {
        public int Id { get; set; }

        [Required]
        public string ToEmail { get; set; } = string.Empty;

        [Required]
        public string Subject { get; set; } = string.Empty;

        public string? Body { get; set; }

        /// <summary>
        /// sent, failed, pending
        /// </summary>
        public string Status { get; set; } = "pending";

        public string? ErrorMessage { get; set; }

        public int? RelatedUserId { get; set; }

        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SentAt { get; set; }

        // Navigation properties
        public virtual User? RelatedUser { get; set; }
    }
}
