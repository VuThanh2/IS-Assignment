namespace UniversityRecords.Domain;

public sealed class UserRole
{
    private UserRole()
    {
    }

    internal UserRole(Guid userId, RoleName role)
    {
        UserId = userId;
        Role = role;
    }

    public Guid UserId { get; private set; }

    public RoleName Role { get; private set; }
}
