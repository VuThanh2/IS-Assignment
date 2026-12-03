using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class AssignRoleCommand(IAppDbContext db, ICurrentUser currentUser, IAuditLogger auditLogger)
{
    public async Task<Result> ExecuteAsync(Guid userId, AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return UserErrors.NotFound;
        }

        var assigned = user.AssignRole(request.Role, currentUser.Id);
        if (assigned.IsFailure)
        {
            if (assigned.Error.Type == ErrorType.Forbidden)
            {
                await auditLogger.WriteAsync(
                    new AuditEvent(AuditEventType.AccessDenied, AuditResult.Denied, AuditTargets.User, user.Id.ToString(), $"action=assign_role role={request.Role} reason=self"),
                    cancellationToken);
            }

            return assigned;
        }

        auditLogger.Add(new AuditEvent(
            AuditEventType.RoleAssigned, AuditResult.Success, AuditTargets.User, user.Id.ToString(), $"role={request.Role}"));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
