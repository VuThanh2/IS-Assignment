using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public interface IAuditLogger
{
    /// <summary>Ghi cùng <c>SaveChangesAsync</c> của use case: dữ liệu và log được lưu cùng nhau hoặc không lưu gì.</summary>
    void Add(AuditEvent auditEvent);

    /// <summary>Ghi ngay, cho request bị từ chối hoặc thất bại (không có thay đổi dữ liệu đi kèm).</summary>
    Task WriteAsync(AuditEvent auditEvent, CancellationToken cancellationToken);
}

/// <summary>Details chỉ chứa field chọn sẵn, không serialize nguyên request.</summary>
public sealed record AuditEvent(
    AuditEventType EventType,
    AuditResult Result,
    string TargetType,
    string? TargetId = null,
    string? Details = null)
{
    /// <summary>Mặc định lấy từ session; login đặt tường minh vì lúc đó chưa có session.</summary>
    public Guid? ActorUserId { get; init; }

    public string? ActorUsername { get; init; }
}

public static class AuditTargets
{
    public const string User = nameof(User);
    public const string StudentProfile = nameof(StudentProfile);
    public const string Course = nameof(Course);
    public const string Enrollment = nameof(Enrollment);
    public const string Endpoint = nameof(Endpoint);
}
