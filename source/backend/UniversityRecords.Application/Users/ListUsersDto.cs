using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed record UserDto(Guid Id, string Username, bool IsActive, IReadOnlyList<RoleName> Roles)
{
    public static UserDto From(User user) =>
        new(user.Id, user.Username.Value, user.IsActive, user.Roles.Select(r => r.Role).Order().ToList());
}
