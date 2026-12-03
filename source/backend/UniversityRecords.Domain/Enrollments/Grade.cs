namespace UniversityRecords.Domain;

public sealed class Grade
{
    private Grade()
    {
    }

    public Score Score { get; private set; } = null!;

    public Guid RecordedBy { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }

    internal static Grade Create(Score score, Guid lecturerId, DateTimeOffset recordedAt) => new()
    {
        Score = score,
        RecordedBy = lecturerId,
        RecordedAt = recordedAt
    };

    internal void Update(Score score, Guid lecturerId, DateTimeOffset recordedAt)
    {
        Score = score;
        RecordedBy = lecturerId;
        RecordedAt = recordedAt;
    }
}
