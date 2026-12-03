using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class DisableUserCommand(
    IAppDbContext db, ICurrentUser currentUser, ISessionStore sessionStore, IAuditLogger auditLogger)
{
    public async Task<Result> ExecuteAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return UserErrors.NotFound;
        }

        var disabled = user.Disable(currentUser.Id);
        if (disabled.IsFailure)
        {
            await auditLogger.WriteAsync(
                new AuditEvent(AuditEventType.AccessDenied, AuditResult.Denied, AuditTargets.User, user.Id.ToString(), "action=disable_user reason=self"),
                cancellationToken);
            return disabled;
        }

        auditLogger.Add(new AuditEvent(AuditEventType.UserDisabled, AuditResult.Success, AuditTargets.User, user.Id.ToString()));
        await db.SaveChangesAsync(cancellationToken);

        // Session đang mở mất hiệu lực ngay; mỗi request cũng kiểm tra lại IsActive nên đây là lớp thứ hai.
        await sessionStore.RevokeAllAsync(user.Id, cancellationToken);
        return Result.Success();
    }
}
