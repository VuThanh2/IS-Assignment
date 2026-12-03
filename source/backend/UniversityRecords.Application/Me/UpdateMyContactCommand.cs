using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Request chỉ có field liên lạc, nên Student không sửa được mã SV hay họ tên.</summary>
public sealed class UpdateMyContactCommand(IAppDbContext db, ICurrentUser currentUser)
{
    public async Task<Result<ContactInfoDto>> ExecuteAsync(ContactInfoDto request, CancellationToken cancellationToken)
    {
        var contactInfo = request.ToDomain();
        if (contactInfo.IsFailure)
        {
            return contactInfo.Error;
        }

        var profile = await db.StudentProfiles.SingleOrDefaultAsync(p => p.Id == currentUser.Id, cancellationToken);
        if (profile is null)
        {
            return StudentErrors.NotFound;
        }

        profile.UpdateContactInfo(contactInfo.Value);
        await db.SaveChangesAsync(cancellationToken);
        return ContactInfoDto.From(profile.ContactInfo);
    }
}
