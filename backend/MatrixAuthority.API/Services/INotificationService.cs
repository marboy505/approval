using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public interface INotificationService
    {
        /// <summary>
        /// Create in-app notification
        /// </summary>
        Task<Notification> CreateNotificationAsync(
            int userId,
            string title,
            string message,
            string type,
            string? relatedEntityType = null,
            int? relatedEntityId = null);

        /// <summary>
        /// Get unread notifications for user
        /// </summary>
        Task<List<Notification>> GetUnreadNotificationsAsync(int userId);

        /// <summary>
        /// Get all notifications for user
        /// </summary>
        Task<List<Notification>> GetNotificationsAsync(int userId, int skip = 0, int take = 20);

        /// <summary>
        /// Mark notification as read
        /// </summary>
        Task MarkAsReadAsync(int notificationId, int userId);

        /// <summary>
        /// Mark all notifications as read
        /// </summary>
        Task MarkAllAsReadAsync(int userId);

        /// <summary>
        /// Delete notification
        /// </summary>
        Task DeleteNotificationAsync(int notificationId, int userId);

        /// <summary>
        /// Get unread count
        /// </summary>
        Task<int> GetUnreadCountAsync(int userId);

        /// <summary>
        /// Send real-time notification via WebSocket
        /// </summary>
        Task SendRealTimeNotificationAsync(int userId, object notification);

        /// <summary>
        /// Notify task assigned to approver
        /// </summary>
        Task NotifyTaskAssignedAsync(int approverId, ApprovalStepInstance step);

        /// <summary>
        /// Notify requester about approval status change
        /// </summary>
        Task NotifyRequestStatusChangeAsync(int requesterId, ApprovalRequest request);
    }
}
