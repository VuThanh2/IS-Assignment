using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Infrastructure;

internal sealed class AuditLogger(AppDbContext db, ICurrentUser currentUser, TimeProvider timeProvider) : IAuditLogger
{
    public void Add(AuditEvent auditEvent) => db.AuditLogs.Add(ToAuditLog(auditEvent));

    public async Task WriteAsync(AuditEvent auditEvent, CancellationToken cancellationToken)
    {
        Add(auditEvent);
        await db.SaveChangesAsync(cancellationToken);
    }

    private AuditLog ToAuditLog(AuditEvent auditEvent)
    {
        // Actor đặt tường minh (login) thì dùng nguyên, kể cả khi request đang mang session của người khác.
        var explicitActor = auditEvent.ActorUserId is not null || auditEvent.ActorUsername is not null;
        var fromSession = !explicitActor && currentUser.IsAuthenticated;

        return AuditLog.Record(
            timeProvider.GetUtcNow(),
            explicitActor ? auditEvent.ActorUserId : fromSession ? currentUser.Id : null,
            explicitActor ? auditEvent.ActorUsername : fromSession ? currentUser.Username : null,
            auditEvent.EventType,
            auditEvent.TargetType,
            auditEvent.TargetId,
            auditEvent.Result,
            auditEvent.Details);
    }
}
