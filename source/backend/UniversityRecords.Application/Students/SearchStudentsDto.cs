namespace UniversityRecords.Application;

public sealed record SearchStudentsRequest(string? Search);

public sealed record StudentSummaryDto(Guid Id, string StudentCode, string FullName);
