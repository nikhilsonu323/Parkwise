using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Parkwise.Api.Authorization;

public sealed class RequirePrivilegeAttribute(string privilege)
    : AuthorizeAttribute(policy: $"{PolicyPrefix}{privilege}")
{
    public const string PolicyPrefix = "Privilege:";
}

public sealed class PrivilegeRequirement(string privilege) : IAuthorizationRequirement
{
    public string Privilege { get; } = privilege;
}

public sealed class PrivilegeAuthorizationHandler : AuthorizationHandler<PrivilegeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PrivilegeRequirement requirement)
    {
        if (context.User.HasClaim("privilege", requirement.Privilege))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public sealed class PrivilegeAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(RequirePrivilegeAttribute.PolicyPrefix, StringComparison.Ordinal))
        {
            var privilege = policyName[RequirePrivilegeAttribute.PolicyPrefix.Length..];
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PrivilegeRequirement(privilege))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return base.GetPolicyAsync(policyName);
    }
}
