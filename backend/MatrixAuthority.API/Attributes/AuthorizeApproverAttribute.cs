using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using System.Security.Claims;

namespace MatrixAuthority.API.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class AuthorizeApproverAttribute : Attribute, IAsyncActionFilter
    {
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

            // Get requestId and stepId from route parameters
            if (!context.ActionArguments.TryGetValue("requestId", out var requestIdObj) ||
                !int.TryParse(requestIdObj?.ToString(), out int requestId))
            {
                context.Result = new BadRequestObjectResult(new { error = "Invalid request ID" });
                return;
            }

            if (!context.ActionArguments.TryGetValue("stepId", out var stepIdObj) ||
                !int.TryParse(stepIdObj?.ToString(), out int stepId))
            {
                context.Result = new BadRequestObjectResult(new { error = "Invalid step ID" });
                return;
            }

            // Check if user is authorized to approve this step
            var stepInstance = await dbContext.ApprovalStepInstances
                .Include(s => s.Request)
                .FirstOrDefaultAsync(s => s.Id == stepId && s.RequestId == requestId);

            if (stepInstance == null)
            {
                context.Result = new NotFoundObjectResult(new { error = "Approval step not found" });
                return;
            }

            // Check if step is already processed
            if (stepInstance.Status != "pending")
            {
                context.Result = new BadRequestObjectResult(new { error = $"This step has already been {stepInstance.Status}" });
                return;
            }

            // Check if user is assigned to this step
            if (stepInstance.ApproverUserId.HasValue)
            {
                if (stepInstance.ApproverUserId.Value != userId)
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }
            else if (!string.IsNullOrEmpty(stepInstance.ApproverRole))
            {
                // Check if user has the required role (position/department)
                var user = await dbContext.Users.FindAsync(userId);
                if (user == null ||
                    (user.Position != stepInstance.ApproverRole && user.Department != stepInstance.ApproverRole))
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
