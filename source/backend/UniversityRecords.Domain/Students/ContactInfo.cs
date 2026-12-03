using System.Text.RegularExpressions;

namespace UniversityRecords.Domain;

/// <summary>
/// Address không chặn ký tự HTML: control cho XSS là output encoding ở client,
/// và test T19 cần lưu được script để kiểm chứng điều đó.
/// </summary>
public sealed partial record ContactInfo
{
    public const int EmailMaxLength = 254;
    public const int PhoneMaxLength = 16;
    public const int AddressMaxLength = 200;

    private ContactInfo(string email, string? phone, string? address)
    {
        Email = email;
        Phone = phone;
        Address = address;
    }

    public string Email { get; private init; }

    public string? Phone { get; private init; }

    public string? Address { get; private init; }

    public static Result<ContactInfo> Create(string? email, string? phone, string? address)
    {
        if (!IsValidEmail(email))
        {
            return StudentErrors.InvalidEmail;
        }

        if (!IsValidPhone(phone))
        {
            return StudentErrors.InvalidPhone;
        }

        if (!IsValidAddress(address))
        {
            return StudentErrors.InvalidAddress;
        }

        return new ContactInfo(email!.Trim(), NullIfBlank(phone), NullIfBlank(address));
    }

    public static bool IsValidEmail(string? email)
    {
        var normalized = email?.Trim() ?? string.Empty;
        return normalized.Length <= EmailMaxLength && EmailPattern().IsMatch(normalized);
    }

    /// <summary>Phone không bắt buộc.</summary>
    public static bool IsValidPhone(string? phone)
    {
        var normalized = NullIfBlank(phone);
        return normalized is null || PhonePattern().IsMatch(normalized);
    }

    /// <summary>Address không bắt buộc.</summary>
    public static bool IsValidAddress(string? address) => (NullIfBlank(address)?.Length ?? 0) <= AddressMaxLength;

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    [GeneratedRegex(@"\A[^@\s]+@[^@\s]+\.[^@\s]+\z")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"\A\+?[0-9]{9,15}\z")]
    private static partial Regex PhonePattern();
}
