using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid Id =>
        IsAuthenticated && Guid.TryParse(Principal!.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new InvalidOperationException("The current request has no authenticated user.");

    public string? Username => IsAuthenticated ? Principal!.Identity!.Name : null;

    public bool IsInRole(RoleName role) => Principal?.IsInRole(role.ToString()) == true;
}
