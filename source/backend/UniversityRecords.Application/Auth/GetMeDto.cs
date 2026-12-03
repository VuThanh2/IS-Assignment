using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed record CurrentUserDto(Guid Id, string Username, IReadOnlyList<RoleName> Roles)
{
    public static CurrentUserDto From(User user) =>
        new(user.Id, user.Username.Value, user.Roles.Select(r => r.Role).Order().ToList());
}
