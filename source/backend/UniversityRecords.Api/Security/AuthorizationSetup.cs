using Microsoft.AspNetCore.Authorization;
using UniversityRecords.Application;

namespace UniversityRecords.Api;

internal static class AuthorizationSetup
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        var builder = services.AddAuthorizationBuilder()
            // Default-deny: endpoint không khai báo [Authorize] / [AllowAnonymous] bị từ chối với mọi user.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireAssertion(_ => false)
                .Build());

        foreach (var definition in Policies.All)
        {
            builder.AddPolicy(definition.Name, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(definition.Roles.Select(role => role.ToString())));
        }

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, AuditingAuthorizationResultHandler>();
        return services;
    }
}
