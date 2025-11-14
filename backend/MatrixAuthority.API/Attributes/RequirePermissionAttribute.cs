using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;

namespace MatrixAuthority.API.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class RequirePermissionAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _requiredPermission;

        public RequirePermissionAttribute(string requiredPermission = "approver")
        {
            _requiredPermission = requiredPermission;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var dbContext = httpContext.RequestServices.GetRequiredService<ApplicationDbContext>();

            // Get user ID from claims
            var userIdClaim = httpContext.User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                context.Result = new UnauthorizedObjectResult(new { error = "User not authenticated" });
                return;
            }

            // Check if user is active
            var user = await dbContext.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
            {
                context.Result = new UnauthorizedObjectResult(new { error = "User account is not active" });
                return;
            }

            // For admin-level operations, check if user has admin permission for any application
            if (_requiredPermission == "admin")
            {
                var hasAdminPermission = await dbContext.UserApplicationPermissions
                    .AnyAsync(p => p.UserId == userId && p.PermissionLevel == "admin");

                if (!hasAdminPermission)
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }

            // User is authorized, continue to action
            await next();
        }
    }
}
