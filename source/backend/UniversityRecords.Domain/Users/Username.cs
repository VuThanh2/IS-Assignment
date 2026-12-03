using System.Text.RegularExpressions;

namespace UniversityRecords.Domain;

public sealed partial record Username
{
    public const int MaxLength = 32;

    private Username(string value) => Value = value;

    public string Value { get; }

    public static Result<Username> Create(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant() ?? string.Empty;
        return Pattern().IsMatch(normalized) ? new Username(normalized) : UserErrors.InvalidUsername;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"\A[a-z0-9._]{3,32}\z")]
    private static partial Regex Pattern();
}
