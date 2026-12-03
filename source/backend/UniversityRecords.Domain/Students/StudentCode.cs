using System.Text.RegularExpressions;

namespace UniversityRecords.Domain;

public sealed partial record StudentCode
{
    public const int Length = 8;

    private StudentCode(string value) => Value = value;

    public string Value { get; }

    public static Result<StudentCode> Create(string? value)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
        return Pattern().IsMatch(normalized) ? new StudentCode(normalized) : StudentErrors.InvalidStudentCode;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"\A[A-Z0-9]{8}\z")]
    private static partial Regex Pattern();
}
