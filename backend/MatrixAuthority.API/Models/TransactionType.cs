using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Transaction Type - Jenis transaksi yang memerlukan approval
    /// (PURCHASE_REQUISITION, INVOICE_PAYMENT, LEAVE_REQUEST, dll)
    /// </summary>
    public class TransactionType
    {
        public int Id { get; set; }

        [Required]
        public string TypeCode { get; set; } = string.Empty; // PURCHASE_REQUISITION

        [Required]
        public string TypeName { get; set; } = string.Empty; // Purchase Requisition

        public string? Description { get; set; }

        public int ApplicationId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Application? Application { get; set; }
        public virtual ICollection<WorkflowRule> WorkflowRules { get; set; } = new List<WorkflowRule>();
    }
}
