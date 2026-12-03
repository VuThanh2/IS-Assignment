namespace UniversityRecords.Application;

public sealed class GetMyEnrollmentsQuery(IAppDbContext db, ICurrentUser currentUser)
{
    public Task<List<StudentEnrollmentDto>> ExecuteAsync(CancellationToken cancellationToken) =>
        db.ListStudentEnrollmentsAsync(currentUser.Id, cancellationToken);
}
