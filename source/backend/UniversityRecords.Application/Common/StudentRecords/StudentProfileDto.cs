namespace UniversityRecords.Application;

public sealed record StudentProfileDto(
    Guid Id,
    string Username,
    string StudentCode,
    string FullName,
    ContactInfoDto ContactInfo);
