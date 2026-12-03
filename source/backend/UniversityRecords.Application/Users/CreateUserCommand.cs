using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class CreateUserCommand(IAppDbContext db, IPasswordHasher passwordHasher, IAuditLogger auditLogger)
{
    public async Task<Result<UserDto>> ExecuteAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var username = Username.Create(request.Username);
        if (username.IsFailure)
        {
            return username.Error;
        }

        if (await db.Users.AnyAsync(u => u.Username == username.Value, cancellationToken))
        {
            return UserErrors.UsernameTaken;
        }

        var user = User.Create(username.Value, passwordHasher.Hash(request.Password));
        db.Users.Add(user);
        auditLogger.Add(new AuditEvent(
            AuditEventType.UserCreated, AuditResult.Success, AuditTargets.User, user.Id.ToString(), $"username={user.Username}"));
        await db.SaveChangesAsync(cancellationToken);

        return UserDto.From(user);
    }
}
