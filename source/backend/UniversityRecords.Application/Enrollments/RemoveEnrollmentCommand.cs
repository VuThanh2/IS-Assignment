using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Xóa cứng, chỉ khi chưa có điểm; dấu vết nằm ở audit log.</summary>
public sealed class RemoveEnrollmentCommand(IAppDbContext db, IAuditLogger auditLogger)
{
    public async Task<Result> ExecuteAsync(Guid enrollmentId, CancellationToken cancellationToken)
    {
        var enrollment = await db.Enrollments.SingleOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken);
        if (enrollment is null)
        {
            return EnrollmentErrors.NotFound;
        }

        var removable = enrollment.EnsureCanBeRemoved();
        if (removable.IsFailure)
        {
            return removable;
        }

        var courseCode = await db.Courses
            .Where(c => c.Id == enrollment.CourseId)
            .Select(c => c.Code)
            .SingleAsync(cancellationToken);

        db.Enrollments.Remove(enrollment);
        auditLogger.Add(new AuditEvent(
            AuditEventType.EnrollmentRemoved, AuditResult.Success, AuditTargets.Enrollment, enrollment.Id.ToString(),
            $"student={enrollment.StudentId} course={courseCode}"));
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
