using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Services
{
    /// <summary>
    /// Task Service Implementation
    /// Mengelola "My Tasks" - daftar approval yang pending untuk user
    /// </summary>
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all pending approval tasks untuk user
        /// Mencari berdasarkan:
        /// 1. Direct assignment (ApproverUserId = userId)
        /// 2. Role assignment (user punya role yang diminta)
        /// 3. Group assignment (user adalah member dari group)
        /// SPECIAL: Administrator (userId = 1 atau username = 'admin') bisa lihat SEMUA tasks
        /// </summary>
        public async Task<List<ApprovalStepInstance>> GetMyTasksAsync(int userId)
        {
            // Get user dengan roles dan groups
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.GroupMemberships)
                    .ThenInclude(gm => gm.Group)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new List<ApprovalStepInstance>();
            }

            // Check if user is administrator
            bool isAdmin = user.Username.ToLower() == "admin" ||
                           user.Id == 1 ||
                           user.UserRoles.Any(ur => ur.Role != null &&
                                                   (ur.Role.RoleCode == "SUPER_ADMIN" ||
                                                    ur.Role.RoleCode == "SYS_ADMIN"));

            // If admin, return ALL pending tasks with full details
            if (isAdmin)
            {
                var allTasks = await _context.ApprovalStepInstances
                    .Include(s => s.Request)
                        .ThenInclude(r => r.Application)
                    .Include(s => s.Request)
                        .ThenInclude(r => r.Requester)
                    .Include(s => s.AssignedApprover)
                    .Where(s => s.Status == "pending")
                    .OrderBy(s => s.CreatedAt)
                    .ToListAsync();

                return allTasks.Where(t => t.Request != null).ToList();
            }

            // For regular users, filter by assignment
            var roleCodes = user.UserRoles
                .Where(ur => ur.Role != null && ur.Role.IsActive)
                .Select(ur => ur.Role.RoleCode)
                .ToList();

            var groupCodes = user.GroupMemberships
                .Where(gm => gm.Group != null && gm.Group.IsActive)
                .Select(gm => gm.Group.GroupCode)
                .ToList();

            // Query untuk find pending tasks
            var tasks = await _context.ApprovalStepInstances
                .Include(s => s.Request)
                    .ThenInclude(r => r.Application)
                .Include(s => s.Request)
                    .ThenInclude(r => r.Requester)
                .Include(s => s.AssignedApprover)
                .Where(s => s.Status == "pending" &&
                           (
                               // Direct assignment
                               s.ApproverUserId == userId ||
                               // Role assignment
                               (!string.IsNullOrEmpty(s.ApproverRole) && roleCodes.Contains(s.ApproverRole)) ||
                               // Group assignment
                               (!string.IsNullOrEmpty(s.ApproverRole) && groupCodes.Contains(s.ApproverRole))
                           ))
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();

            // Filter out any tasks where Request is null to avoid null reference
            return tasks.Where(t => t.Request != null).ToList();
        }

        /// <summary>
        /// Get task count
        /// </summary>
        public async Task<int> GetMyTaskCountAsync(int userId)
        {
            var tasks = await GetMyTasksAsync(userId);
            return tasks.Count;
        }

        /// <summary>
        /// Validasi apakah user berhak approve step tertentu
        /// </summary>
        public async Task<bool> CanUserApproveStepAsync(int userId, int stepId)
        {
            var step = await _context.ApprovalStepInstances
                .FirstOrDefaultAsync(s => s.Id == stepId);

            if (step == null || step.Status != "pending")
            {
                return false;
            }

            // Direct assignment
            if (step.ApproverUserId == userId)
            {
                return true;
            }

            // Check role
            if (!string.IsNullOrEmpty(step.ApproverRole))
            {
                var hasRole = await _context.UserRoles
                    .AnyAsync(ur => ur.UserId == userId &&
                                   ur.Role != null &&
                                   ur.Role.RoleCode == step.ApproverRole &&
                                   ur.Role.IsActive);

                if (hasRole) return true;

                // Check group
                var inGroup = await _context.GroupMembers
                    .AnyAsync(gm => gm.UserId == userId &&
                                   gm.Group != null &&
                                   gm.Group.GroupCode == step.ApproverRole &&
                                   gm.Group.IsActive);

                if (inGroup) return true;
            }

            return false;
        }
    }
}
