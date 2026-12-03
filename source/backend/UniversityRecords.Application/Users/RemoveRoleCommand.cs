using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class RemoveRoleCommand(IAppDbContext db, ICurrentUser currentUser, IAuditLogger auditLogger)
{
    public async Task<Result> ExecuteAsync(Guid userId, RoleName role, CancellationToken cancellationToken)
    {
        // Role đến từ route, không qua validator: số nguyên bất kỳ vẫn bind được vào enum.
        if (!Enum.IsDefined(role))
        {
            return UserErrors.InvalidRole;
        }

        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return UserErrors.NotFound;
        }

        var removed = user.RemoveRole(role, currentUser.Id);
        if (removed.IsFailure)
        {
            if (removed.Error.Type == ErrorType.Forbidden)
            {
                await auditLogger.WriteAsync(
                    new AuditEvent(AuditEventType.AccessDenied, AuditResult.Denied, AuditTargets.User, user.Id.ToString(), $"action=remove_role role={role} reason=self"),
                    cancellationToken);
            }

            return removed;
        }

        auditLogger.Add(new AuditEvent(
            AuditEventType.RoleRemoved, AuditResult.Success, AuditTargets.User, user.Id.ToString(), $"role={role}"));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
