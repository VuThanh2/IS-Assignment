namespace UniversityRecords.Domain;

public sealed class StudentProfile
{
    public const int FullNameMaxLength = 100;

    private StudentProfile()
    {
    }

    /// <summary>Bằng <see cref="User.Id"/> (shared primary key): kiểm tra ownership chỉ là so sánh ID.</summary>
    public Guid Id { get; private set; }

    public StudentCode StudentCode { get; private set; } = null!;

    public string FullName { get; private set; } = null!;

    public ContactInfo ContactInfo { get; private set; } = null!;

    public static Result<StudentProfile> Create(
        Guid userId, StudentCode studentCode, string? fullName, ContactInfo contactInfo)
    {
        var normalizedName = NormalizeFullName(fullName);
        if (normalizedName is null)
        {
            return StudentErrors.InvalidFullName;
        }

        return new StudentProfile
        {
            Id = userId,
            StudentCode = studentCode,
            FullName = normalizedName,
            ContactInfo = contactInfo
        };
    }

    public Result UpdateRecord(StudentCode studentCode, string? fullName, ContactInfo contactInfo)
    {
        var normalizedName = NormalizeFullName(fullName);
        if (normalizedName is null)
        {
            return StudentErrors.InvalidFullName;
        }

        StudentCode = studentCode;
        FullName = normalizedName;
        ContactInfo = contactInfo;
        return Result.Success();
    }

    public void UpdateContactInfo(ContactInfo contactInfo) => ContactInfo = contactInfo;

    public static bool IsValidFullName(string? fullName) => NormalizeFullName(fullName) is not null;

    private static string? NormalizeFullName(string? fullName)
    {
        var trimmed = fullName?.Trim();
        return string.IsNullOrEmpty(trimmed) || trimmed.Length > FullNameMaxLength ? null : trimmed;
    }
}
