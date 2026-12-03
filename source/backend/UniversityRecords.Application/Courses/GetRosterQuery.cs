using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class GetRosterQuery(IAppDbContext db, CourseAccessPolicy courseAccess, IAuditLogger auditLogger)
{
    public async Task<Result<RosterDto>> ExecuteAsync(Guid courseId, CancellationToken cancellationToken)
    {
        var course = await db.Courses.AsNoTracking().SingleOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        if (course is null)
        {
            return CourseErrors.NotFound;
        }

        if (!courseAccess.CanViewRoster(course))
        {
            await auditLogger.WriteAsync(
                new AuditEvent(AuditEventType.RecordAccessDenied, AuditResult.Denied, AuditTargets.Course, course.Id.ToString(), $"course={course.Code} reason=not_assigned"),
                cancellationToken);
            return CourseErrors.NotAssigned;
        }

        var rows = await (
                from enrollment in db.Enrollments.AsNoTracking()
                join profile in db.StudentProfiles.AsNoTracking() on enrollment.StudentId equals profile.Id
                where enrollment.CourseId == courseId
                orderby profile.FullName
                select new { enrollment.Id, StudentId = profile.Id, profile.StudentCode, profile.FullName, enrollment.Grade })
            .ToListAsync(cancellationToken);

        var students = rows
            .Select(r => new RosterEntryDto(
                r.Id, r.StudentId, r.StudentCode.Value, r.FullName, r.Grade?.Score.Value, r.Grade?.RecordedAt))
            .ToList();

        return new RosterDto(new CourseDto(course.Id, course.Code, course.Name), students);
    }
}
