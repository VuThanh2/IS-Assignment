using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class CreateEnrollmentCommand(IAppDbContext db, IAuditLogger auditLogger, TimeProvider timeProvider)
{
    public async Task<Result<EnrollmentDto>> ExecuteAsync(CreateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        if (!await db.StudentProfiles.AnyAsync(p => p.Id == request.StudentId, cancellationToken))
        {
            return StudentErrors.NotFound;
        }

        var student = await db.Users.AsNoTracking().SingleAsync(u => u.Id == request.StudentId, cancellationToken);
        if (!student.HasRole(RoleName.Student))
        {
            return StudentErrors.AccountNotStudent;
        }

        var courseCode = await db.Courses
            .Where(c => c.Id == request.CourseId)
            .Select(c => c.Code)
            .SingleOrDefaultAsync(cancellationToken);
        if (courseCode is null)
        {
            return CourseErrors.NotFound;
        }

        var alreadyEnrolled = await db.Enrollments.AnyAsync(
            e => e.StudentId == request.StudentId && e.CourseId == request.CourseId, cancellationToken);
        if (alreadyEnrolled)
        {
            return EnrollmentErrors.AlreadyEnrolled;
        }

        var enrollment = Enrollment.Create(request.StudentId, request.CourseId, timeProvider.GetUtcNow());
        db.Enrollments.Add(enrollment);
        auditLogger.Add(new AuditEvent(
            AuditEventType.EnrollmentCreated, AuditResult.Success, AuditTargets.Enrollment, enrollment.Id.ToString(),
            $"student={enrollment.StudentId} course={courseCode}"));
        await db.SaveChangesAsync(cancellationToken);

        return new EnrollmentDto(enrollment.Id, enrollment.StudentId, enrollment.CourseId, enrollment.EnrolledAt);
    }
}
