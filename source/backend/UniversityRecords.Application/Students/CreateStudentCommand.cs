using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class CreateStudentCommand(IAppDbContext db)
{
    public async Task<Result<StudentProfileDto>> ExecuteAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var username = Username.Create(request.Username);
        if (username.IsFailure)
        {
            return username.Error;
        }

        var studentCode = StudentCode.Create(request.StudentCode);
        if (studentCode.IsFailure)
        {
            return studentCode.Error;
        }

        var contactInfo = request.ContactInfo.ToDomain();
        if (contactInfo.IsFailure)
        {
            return contactInfo.Error;
        }

        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Username == username.Value, cancellationToken);
        if (user is null)
        {
            return UserErrors.NotFound;
        }

        if (!user.HasRole(RoleName.Student))
        {
            return StudentErrors.AccountNotStudent;
        }

        if (await db.StudentProfiles.AnyAsync(p => p.Id == user.Id, cancellationToken))
        {
            return StudentErrors.ProfileAlreadyExists;
        }

        if (await db.StudentProfiles.AnyAsync(p => p.StudentCode == studentCode.Value, cancellationToken))
        {
            return StudentErrors.StudentCodeTaken;
        }

        var profile = StudentProfile.Create(user.Id, studentCode.Value, request.FullName, contactInfo.Value);
        if (profile.IsFailure)
        {
            return profile.Error;
        }

        db.StudentProfiles.Add(profile.Value);
        await db.SaveChangesAsync(cancellationToken);

        return new StudentProfileDto(
            user.Id, user.Username.Value, profile.Value.StudentCode.Value, profile.Value.FullName, ContactInfoDto.From(profile.Value.ContactInfo));
    }
}
