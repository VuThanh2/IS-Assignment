using System.Security.Claims;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

/// <summary>Claims của một session: dùng khi đăng nhập và khi <see cref="DbSessionStore"/> dựng lại từ DB.</summary>
public static class SessionPrincipal
{
    public static ClaimsPrincipal Create(Guid userId, string username, IEnumerable<RoleName> roles, string authenticationType)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, username)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role.ToString())));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType));
    }
}
