namespace UniversityRecords.Application;

public sealed record UpdateStudentRequest(string StudentCode, string FullName, ContactInfoDto ContactInfo);
