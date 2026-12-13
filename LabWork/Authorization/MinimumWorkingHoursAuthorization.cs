using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace LabWork.Authorization;

public class MinimumWorkingHoursRequirement : IAuthorizationRequirement
{
    public int MinimumHours { get; }

    public MinimumWorkingHoursRequirement(int minimumHours)
    {
        MinimumHours = minimumHours;
    }
}

public class MinimumWorkingHoursHandler : AuthorizationHandler<MinimumWorkingHoursRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumWorkingHoursRequirement requirement)
    {
        var rawValue = context.User.FindFirstValue("WorkingHours");
        if (int.TryParse(rawValue, out var hours) && hours >= requirement.MinimumHours)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}