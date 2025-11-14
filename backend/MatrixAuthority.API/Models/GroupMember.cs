namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Many-to-Many relationship: ApprovalGroup - User
    /// </summary>
    public class GroupMember
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApprovalGroup? Group { get; set; }
        public virtual User? User { get; set; }
    }
}
