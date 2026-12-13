using System.Security.Claims;
using BiblioCitation.Data.Models;
using Microsoft.AspNetCore.Authorization;

namespace LabWork.Authorization;

public class IsPublicationAuthorRequirement : IAuthorizationRequirement
{
}

public class IsPublicationAuthorHandler : AuthorizationHandler<IsPublicationAuthorRequirement, Publication>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        IsPublicationAuthorRequirement requirement,
        Publication resource)
    {
        var currentUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(currentUserId) && resource.UserId == currentUserId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}