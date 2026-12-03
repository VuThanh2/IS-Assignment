namespace UniversityRecords.Domain;

/// <summary>
/// Append-only: chỉ có factory, không có method thay đổi.
/// Không được chứa mật khẩu, session token, connection string hay giá trị điểm.
/// </summary>
public sealed class AuditLog
{
    public const int ActorUsernameMaxLength = 64;
    public const int TargetTypeMaxLength = 64;
    public const int TargetIdMaxLength = 128;
    public const int DetailsMaxLength = 500;

    private AuditLog()
    {
    }

    public long Id { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public Guid? ActorUserId { get; private set; }

    /// <summary>Login thất bại thì là username đã nhập (đã cắt ngắn).</summary>
    public string? ActorUsername { get; private set; }

    public AuditEventType EventType { get; private set; }

    public string TargetType { get; private set; } = null!;

    public string? TargetId { get; private set; }

    public AuditResult Result { get; private set; }

    public string? Details { get; private set; }

    public static AuditLog Record(
        DateTimeOffset timestamp,
        Guid? actorUserId,
        string? actorUsername,
        AuditEventType eventType,
        string targetType,
        string? targetId,
        AuditResult result,
        string? details)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetType);

        return new AuditLog
        {
            Timestamp = timestamp.ToUniversalTime(),
            ActorUserId = actorUserId,
            ActorUsername = Truncate(actorUsername, ActorUsernameMaxLength),
            EventType = eventType,
            TargetType = Truncate(targetType, TargetTypeMaxLength)!,
            TargetId = Truncate(targetId, TargetIdMaxLength),
            Result = result,
            Details = Truncate(details, DetailsMaxLength)
        };
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
