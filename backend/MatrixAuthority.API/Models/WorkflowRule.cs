using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrixAuthority.API.Models
{
    /// <summary>
    /// Workflow Rule - Dynamic rule untuk menentukan approval flow
    /// Mirip dengan Oracle BPM Authority Matrix
    /// </summary>
    public class WorkflowRule
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        /// <summary>
        /// Transaction Type: PURCHASE_REQUISITION, INVOICE_PAYMENT, LEAVE_REQUEST, dll
        /// </summary>
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Priority untuk urutan evaluasi rule (1 = highest)
        /// </summary>
        public int Priority { get; set; }

        /// <summary>
        /// Conditions dalam format JSON
        /// Contoh: {"field": "amount", "operator": ">", "value": 10000}
        /// Contoh: {"field": "department", "operator": "IN", "value": ["IT", "FINANCE"]}
        /// </summary>
        [Column(TypeName = "json")]
        public string Conditions { get; set; } = "{}";

        /// <summary>
        /// Action Type: REQUIRE_APPROVAL_BY
        /// </summary>
        public string ActionType { get; set; } = "REQUIRE_APPROVAL_BY";

        /// <summary>
        /// Action Details dalam format JSON
        /// SUPERVISORY: {"type": "SUPERVISORY", "levels": 2}
        /// ROLE: {"type": "ROLE", "roleId": "DIRECTOR"}
        /// GROUP: {"type": "GROUP", "groupId": "IT_COMMITTEE"}
        /// USER: {"type": "USER", "userId": 123}
        /// </summary>
        [Column(TypeName = "json")]
        public string ActionDetails { get; set; } = "{}";

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Application? Application { get; set; }
    }
}
