using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class GetStudentEnrollmentsQuery(IAppDbContext db)
{
    public async Task<Result<List<StudentEnrollmentDto>>> ExecuteAsync(Guid studentId, CancellationToken cancellationToken)
    {
        if (!await db.StudentProfiles.AnyAsync(p => p.Id == studentId, cancellationToken))
        {
            return StudentErrors.NotFound;
        }

        return await db.ListStudentEnrollmentsAsync(studentId, cancellationToken);
    }
}
