using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// Task Service - Mengelola task list untuk user
    /// </summary>
    public interface ITaskService
    {
        /// <summary>
        /// Get all pending tasks untuk user tertentu
        /// </summary>
        Task<List<ApprovalStepInstance>> GetMyTasksAsync(int userId);

        /// <summary>
        /// Get task count untuk user
        /// </summary>
        Task<int> GetMyTaskCountAsync(int userId);

        /// <summary>
        /// Check apakah user berhak approve step tertentu
        /// </summary>
        Task<bool> CanUserApproveStepAsync(int userId, int stepId);
    }
}
