namespace MatrixAuthority.API.Models.DTOs
{
    /// <summary>
    /// Rule Condition untuk evaluasi dinamis
    /// </summary>
    public class RuleCondition
    {
        public string Field { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty; // >, <, ==, !=, IN, NOT_IN
        public object? Value { get; set; }
    }

    /// <summary>
    /// Action Details untuk Workflow Rule
    /// </summary>
    public class RuleActionDetails
    {
        public string Type { get; set; } = string.Empty; // SUPERVISORY, ROLE, GROUP, USER
        public int? Levels { get; set; } // Untuk SUPERVISORY
        public string? RoleCode { get; set; } // Untuk ROLE
        public string? GroupCode { get; set; } // Untuk GROUP
        public int? UserId { get; set; } // Untuk USER
    }
}
