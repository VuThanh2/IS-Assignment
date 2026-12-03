using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>StudentId lấy từ session, nên không thể đổi sang sinh viên khác.</summary>
public sealed class GetMyProfileQuery(IAppDbContext db, ICurrentUser currentUser)
{
    public async Task<Result<StudentProfileDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var profile = await db.FindStudentProfileAsync(currentUser.Id, cancellationToken);
        return profile is null ? StudentErrors.NotFound : profile;
    }
}
