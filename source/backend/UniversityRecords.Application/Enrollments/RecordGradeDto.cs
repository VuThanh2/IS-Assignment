namespace UniversityRecords.Application;

public sealed record RecordGradeRequest(decimal Score);

public sealed record GradeDto(Guid EnrollmentId, decimal Score, DateTimeOffset RecordedAt);
