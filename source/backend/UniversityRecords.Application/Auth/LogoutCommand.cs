using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Session phía server bị hủy khi Api sign-out; use case này chỉ ghi log.</summary>
public sealed class LogoutCommand(ICurrentUser currentUser, IAuditLogger auditLogger)
{
    public Task ExecuteAsync(CancellationToken cancellationToken) =>
        auditLogger.WriteAsync(
            new AuditEvent(AuditEventType.Logout, AuditResult.Success, AuditTargets.User, currentUser.Id.ToString()),
            cancellationToken);
}
