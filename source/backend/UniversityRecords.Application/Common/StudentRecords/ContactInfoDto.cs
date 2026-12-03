using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed record ContactInfoDto(string Email, string? Phone = null, string? Address = null)
{
    public static ContactInfoDto From(ContactInfo contactInfo) =>
        new(contactInfo.Email, contactInfo.Phone, contactInfo.Address);

    public Result<ContactInfo> ToDomain() => ContactInfo.Create(Email, Phone, Address);
}
