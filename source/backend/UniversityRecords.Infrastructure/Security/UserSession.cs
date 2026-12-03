namespace UniversityRecords.Infrastructure;

/// <summary>Session phía server của cookie auth; không thuộc Domain.</summary>
internal sealed class UserSession
{
    public const int IdMaxLength = 64;

    public required string Id { get; init; }

    public required Guid UserId { get; init; }

    public required byte[] Ticket { get; set; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; set; }
}
