using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

/// <summary>Ghi audit cho mọi 403 do policy (thiếu role); 403 do scope đã được use case tự ghi.</summary>
internal sealed class AuditingAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            var audit = context.RequestServices.GetRequiredService<IAuditLogger>();
            // Không dùng RequestAborted: client ngắt kết nối không được làm mất log.
            await audit.WriteAsync(CreateEvent(context), CancellationToken.None);
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }

    private static AuditEvent CreateEvent(HttpContext context)
    {
        var endpoint = $"{context.Request.Method} {context.Request.Path}";
        var onDeny = context.GetEndpoint()?.Metadata.GetMetadata<AuditOnDenyAttribute>();

        return onDeny is null
            ? new AuditEvent(AuditEventType.AccessDenied, AuditResult.Denied, AuditTargets.Endpoint, endpoint, "reason=role")
            : new AuditEvent(onDeny.EventType, AuditResult.Denied, onDeny.TargetType,
                context.GetRouteValue("id")?.ToString(), $"reason=role endpoint={endpoint}");
    }
}
