namespace UniversityRecords.Application;

public sealed record RosterDto(CourseDto Course, IReadOnlyList<RosterEntryDto> Students);

public sealed record RosterEntryDto(
    Guid EnrollmentId,
    Guid StudentId,
    string StudentCode,
    string FullName,
    decimal? Score,
    DateTimeOffset? GradedAt);
