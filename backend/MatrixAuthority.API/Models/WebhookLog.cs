using System.ComponentModel.DataAnnotations;

namespace MatrixAuthority.API.Models
{
    public class WebhookLog
    {
        public int Id { get; set; }
        public int? RequestId { get; set; }
        public int? ApplicationId { get; set; }
        public string? EndpointUrl { get; set; }
        public string? RequestBody { get; set; }
        public int? ResponseStatus { get; set; }
        public string? ResponseBody { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApprovalRequest? Request { get; set; }
        public virtual Application? Application { get; set; }
    }
}