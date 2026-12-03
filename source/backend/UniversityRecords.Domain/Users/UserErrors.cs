namespace UniversityRecords.Domain;

public static class UserErrors
{
    public static readonly Error InvalidUsername = Error.Validation(
        "User.InvalidUsername", "Username must be 3-32 characters of a-z, 0-9, '.' or '_'.");

    public static readonly Error InvalidRole = Error.Validation("User.InvalidRole", "Role is not valid.");

    public static readonly Error NotFound = Error.NotFound("User.NotFound", "User was not found.");

    public static readonly Error UsernameTaken = Error.Conflict("User.UsernameTaken", "Username is already taken.");

    public static readonly Error CannotDisableSelf = Error.Forbidden(
        "User.CannotDisableSelf", "You cannot disable your own account.");

    public static readonly Error CannotChangeOwnRoles = Error.Forbidden(
        "User.CannotChangeOwnRoles", "You cannot change your own roles.");

    public static readonly Error RoleAlreadyAssigned = Error.Conflict(
        "User.RoleAlreadyAssigned", "The user already has this role.");

    public static readonly Error RoleNotAssigned = Error.NotFound(
        "User.RoleNotAssigned", "The user does not have this role.");

    public static readonly Error ConflictingRoles = Error.Conflict(
        "User.ConflictingRoles", "SystemAdministrator and SecurityAuditor cannot be held by the same account.");
}
