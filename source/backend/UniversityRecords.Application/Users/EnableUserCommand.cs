using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class EnableUserCommand(IAppDbContext db, IAuditLogger auditLogger)
{
    public async Task<Result> ExecuteAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return UserErrors.NotFound;
        }

        user.Enable();
        auditLogger.Add(new AuditEvent(AuditEventType.UserEnabled, AuditResult.Success, AuditTargets.User, user.Id.ToString()));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
