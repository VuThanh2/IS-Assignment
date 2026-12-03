using UniversityRecords.Domain;

namespace UniversityRecords.Api;

/// <summary>Event ghi khi policy từ chối endpoint này; không có attribute thì ghi <see cref="AuditEventType.AccessDenied"/>.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
internal sealed class AuditOnDenyAttribute(AuditEventType eventType, string targetType) : Attribute
{
    public AuditEventType EventType { get; } = eventType;

    public string TargetType { get; } = targetType;
}
