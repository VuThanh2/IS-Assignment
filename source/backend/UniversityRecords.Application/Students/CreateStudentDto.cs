namespace UniversityRecords.Application;

/// <summary>Gắn hồ sơ vào tài khoản Admin đã tạo (Registrar không tạo tài khoản).</summary>
public sealed record CreateStudentRequest(string Username, string StudentCode, string FullName, ContactInfoDto ContactInfo);
