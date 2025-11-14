using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using MatrixAuthority.API.Hubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

namespace MatrixAuthority.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            ApplicationDbContext context,
            IHubContext<NotificationHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task<Notification> CreateNotificationAsync(
            int userId,
            string title,
            string message,
            string type,
            string? relatedEntityType = null,
            int? relatedEntityId = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                RelatedEntityType = relatedEntityType,
                RelatedEntityId = relatedEntityId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time notification
            await SendRealTimeNotificationAsync(userId, notification);

            return notification;
        }

        public async Task<List<Notification>> GetUnreadNotificationsAsync(int userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Notification>> GetNotificationsAsync(int userId, int skip = 0, int take = 20)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var unreadNotifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteNotificationAsync(int notificationId, int userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task SendRealTimeNotificationAsync(int userId, object notification)
        {
            try
            {
                await _hubContext.Clients
                    .Group($"user_{userId}")
                    .SendAsync("ReceiveNotification", notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send real-time notification to user {userId}");
            }
        }

        public async Task NotifyTaskAssignedAsync(int approverId, ApprovalStepInstance step)
        {
            var request = await _context.ApprovalRequests
                .Include(r => r.Requester)
                .Include(r => r.Application)
                .FirstOrDefaultAsync(r => r.Id == step.RequestId);

            if (request == null) return;

            var title = "New Approval Task";
            var message = $"You have a new approval task for {request.Title} from {request.Requester?.FullName}";

            await CreateNotificationAsync(
                approverId,
                title,
                message,
                "task_assigned",
                "ApprovalStepInstance",
                step.Id);
        }

        public async Task NotifyRequestStatusChangeAsync(int requesterId, ApprovalRequest request)
        {
            var title = $"Approval {request.Status}";
            var message = $"Your request '{request.Title}' has been {request.Status}";

            await CreateNotificationAsync(
                requesterId,
                title,
                message,
                $"request_{request.Status}",
                "ApprovalRequest",
                request.Id);
        }
    }
}
