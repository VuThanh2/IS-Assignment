namespace UniversityRecords.Application;

public sealed record CreateEnrollmentRequest(Guid StudentId, Guid CourseId);

public sealed record EnrollmentDto(Guid Id, Guid StudentId, Guid CourseId, DateTimeOffset EnrolledAt);
