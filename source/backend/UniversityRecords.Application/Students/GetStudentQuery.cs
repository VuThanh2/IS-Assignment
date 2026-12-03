using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class GetStudentQuery(IAppDbContext db)
{
    public async Task<Result<StudentProfileDto>> ExecuteAsync(Guid studentId, CancellationToken cancellationToken)
    {
        var profile = await db.FindStudentProfileAsync(studentId, cancellationToken);
        return profile is null ? StudentErrors.NotFound : profile;
    }
}
