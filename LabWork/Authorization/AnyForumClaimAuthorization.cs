using Microsoft.AspNetCore.Authorization;

namespace LabWork.Authorization;

public class AnyForumClaimRequirement : IAuthorizationRequirement
{
    public IReadOnlyList<string> AllowedClaimTypes { get; }

    public AnyForumClaimRequirement(params string[] allowedClaimTypes)
    {
        AllowedClaimTypes = allowedClaimTypes;
    }
}

public class AnyForumClaimHandler : AuthorizationHandler<AnyForumClaimRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AnyForumClaimRequirement requirement)
    {
        var hasAnyClaim = requirement.AllowedClaimTypes
            .Any(claimType => context.User.HasClaim(c => c.Type == claimType));

        if (hasAnyClaim)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}