using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed record ListAuditLogsRequest(
    AuditEventType? EventType = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    int Page = 1,
    int PageSize = ListAuditLogsRequest.DefaultPageSize)
{
    public const int DefaultPageSize = 50;
    public const int MaxPageSize = 100;
    public const int MaxPage = 100_000;
}

public sealed record AuditLogDto(
    long Id,
    DateTimeOffset Timestamp,
    Guid? ActorUserId,
    string? ActorUsername,
    AuditEventType EventType,
    string TargetType,
    string? TargetId,
    AuditResult Result,
    string? Details);

public sealed record AuditLogPageDto(IReadOnlyList<AuditLogDto> Items, int Page, int PageSize, int TotalCount);
