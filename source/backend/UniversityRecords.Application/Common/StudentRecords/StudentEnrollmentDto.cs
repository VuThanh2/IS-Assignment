namespace UniversityRecords.Application;

public sealed record StudentEnrollmentDto(
    Guid EnrollmentId,
    Guid CourseId,
    string CourseCode,
    string CourseName,
    DateTimeOffset EnrolledAt,
    decimal? Score,
    DateTimeOffset? GradedAt);
