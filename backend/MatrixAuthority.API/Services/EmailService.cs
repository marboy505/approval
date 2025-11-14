using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using System.Net;
using System.Net.Mail;

namespace MatrixAuthority.API.Services
{
    public class EmailService : IEmailService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            int? relatedUserId = null,
            string? relatedEntityType = null,
            int? relatedEntityId = null)
        {
            // Create email log
            var emailLog = new EmailLog
            {
                ToEmail = toEmail,
                Subject = subject,
                Body = body,
                Status = "pending",
                RelatedUserId = relatedUserId,
                RelatedEntityType = relatedEntityType,
                RelatedEntityId = relatedEntityId,
                CreatedAt = DateTime.UtcNow
            };

            _context.EmailLogs.Add(emailLog);
            await _context.SaveChangesAsync();

            try
            {
                // Check if SMTP is configured
                var smtpHost = _configuration["Email:SmtpHost"];
                var smtpPort = _configuration.GetValue<int?>("Email:SmtpPort");
                var smtpUsername = _configuration["Email:SmtpUsername"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var fromEmail = _configuration["Email:FromEmail"] ?? "noreply@matrix-authority.com";
                var fromName = _configuration["Email:FromName"] ?? "Matrix Authority BPM";

                if (string.IsNullOrEmpty(smtpHost))
                {
                    // SMTP not configured, just log to console
                    _logger.LogInformation($"📧 Email (Mock): To={toEmail}, Subject={subject}");
                    _logger.LogInformation($"Body: {body}");

                    emailLog.Status = "sent";
                    emailLog.SentAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    return true;
                }

                // Send actual email via SMTP
                using var smtpClient = new SmtpClient(smtpHost, smtpPort ?? 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);

                emailLog.Status = "sent";
                emailLog.SentAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Email sent successfully to {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to send email to {toEmail}");

                emailLog.Status = "failed";
                emailLog.ErrorMessage = ex.Message;
                await _context.SaveChangesAsync();

                return false;
            }
        }

        public async Task SendTaskAssignmentEmailAsync(
            string toEmail,
            string approverName,
            string requestTitle,
            string requesterName,
            int stepId)
        {
            var subject = "New Approval Task Assigned";
            var body = $@"
                <html>
                <body>
                    <h2>New Approval Task</h2>
                    <p>Hi {approverName},</p>
                    <p>You have been assigned a new approval task:</p>
                    <ul>
                        <li><strong>Request:</strong> {requestTitle}</li>
                        <li><strong>Requester:</strong> {requesterName}</li>
                    </ul>
                    <p>Please review and take action on this request.</p>
                    <p>
                        <a href=""http://localhost:5173/tasks/{stepId}""
                           style=""background-color: #4CAF50; color: white; padding: 10px 20px; text-decoration: none; border-radius: 4px;"">
                            View Task
                        </a>
                    </p>
                    <br>
                    <p>Best regards,<br>Matrix Authority BPM System</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body, null, "ApprovalStepInstance", stepId);
        }

        public async Task SendApprovalStatusEmailAsync(
            string toEmail,
            string requesterName,
            string requestTitle,
            string status,
            int requestId)
        {
            var statusText = status.ToUpper() switch
            {
                "APPROVED" => "Approved ✅",
                "REJECTED" => "Rejected ❌",
                "CANCELLED" => "Cancelled",
                _ => status
            };

            var subject = $"Approval Request {statusText}";
            var body = $@"
                <html>
                <body>
                    <h2>Approval Request {statusText}</h2>
                    <p>Hi {requesterName},</p>
                    <p>Your approval request has been {status.ToLower()}:</p>
                    <ul>
                        <li><strong>Request:</strong> {requestTitle}</li>
                        <li><strong>Status:</strong> {statusText}</li>
                    </ul>
                    <p>
                        <a href=""http://localhost:5173/requests/{requestId}""
                           style=""background-color: #2196F3; color: white; padding: 10px 20px; text-decoration: none; border-radius: 4px;"">
                            View Details
                        </a>
                    </p>
                    <br>
                    <p>Best regards,<br>Matrix Authority BPM System</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body, null, "ApprovalRequest", requestId);
        }
    }
}
