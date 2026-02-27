using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Report.Presentation.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<HasPermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HasPermissionRequirement requirement)
    {
        // Baseline authorization rule while repository contracts are not available in Report.Application:
        // - manager: allow
        // - staff/others: denied by default
        var roleClaim = context.User.FindFirst(claim => claim.Type == ClaimTypes.Role);

        if (roleClaim?.Value == "manager")
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
