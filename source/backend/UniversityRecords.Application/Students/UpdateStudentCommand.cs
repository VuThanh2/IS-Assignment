using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class UpdateStudentCommand(IAppDbContext db)
{
    public async Task<Result<StudentProfileDto>> ExecuteAsync(
        Guid studentId, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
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

        var profile = await db.StudentProfiles.SingleOrDefaultAsync(p => p.Id == studentId, cancellationToken);
        if (profile is null)
        {
            return StudentErrors.NotFound;
        }

        var codeTakenByOther = await db.StudentProfiles.AnyAsync(
            p => p.StudentCode == studentCode.Value && p.Id != studentId, cancellationToken);
        if (codeTakenByOther)
        {
            return StudentErrors.StudentCodeTaken;
        }

        var updated = profile.UpdateRecord(studentCode.Value, request.FullName, contactInfo.Value);
        if (updated.IsFailure)
        {
            return updated.Error;
        }

        await db.SaveChangesAsync(cancellationToken);
        return (await db.FindStudentProfileAsync(studentId, cancellationToken))!;
    }
}
