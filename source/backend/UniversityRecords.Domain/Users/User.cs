namespace UniversityRecords.Domain;

public sealed class User
{
    private readonly List<UserRole> _roles = [];

    private User()
    {
    }

    public Guid Id { get; private set; }

    public Username Username { get; private set; } = null!;

    /// <summary>Chỉ chứa hash PBKDF2, không bao giờ chứa mật khẩu dạng plaintext.</summary>
    public string PasswordHash { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

    public static User Create(Username username, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User
        {
            Id = Guid.CreateVersion7(),
            Username = username,
            PasswordHash = passwordHash,
            IsActive = true
        };
    }

    public bool HasRole(RoleName role) => _roles.Exists(r => r.Role == role);

    public Result Disable(Guid actorId)
    {
        if (actorId == Id)
        {
            return UserErrors.CannotDisableSelf;
        }

        IsActive = false;
        return Result.Success();
    }

    public void Enable() => IsActive = true;

    public Result AssignRole(RoleName role, Guid actorId)
    {
        if (!Enum.IsDefined(role))
        {
            return UserErrors.InvalidRole;
        }

        if (actorId == Id)
        {
            return UserErrors.CannotChangeOwnRoles;
        }

        if (HasRole(role))
        {
            return UserErrors.RoleAlreadyAssigned;
        }

        if (ConflictsWithHeldRole(role))
        {
            return UserErrors.ConflictingRoles;
        }

        _roles.Add(new UserRole(Id, role));
        return Result.Success();
    }

    public Result RemoveRole(RoleName role, Guid actorId)
    {
        if (actorId == Id)
        {
            return UserErrors.CannotChangeOwnRoles;
        }

        var userRole = _roles.Find(r => r.Role == role);
        if (userRole is null)
        {
            return UserErrors.RoleNotAssigned;
        }

        _roles.Remove(userRole);
        return Result.Success();
    }

    // Separation of duties: người quản trị không được đồng thời là người giám sát chính mình.
    private bool ConflictsWithHeldRole(RoleName role) => role switch
    {
        RoleName.SystemAdministrator => HasRole(RoleName.SecurityAuditor),
        RoleName.SecurityAuditor => HasRole(RoleName.SystemAdministrator),
        _ => false
    };
}
