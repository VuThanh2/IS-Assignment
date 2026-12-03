using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class RecordGradeCommand(
    IAppDbContext db,
    ICurrentUser currentUser,
    CourseAccessPolicy courseAccess,
    IAuditLogger auditLogger,
    TimeProvider timeProvider)
{
    public async Task<Result<GradeDto>> ExecuteAsync(
        Guid enrollmentId, RecordGradeRequest request, CancellationToken cancellationToken)
    {
        // Thứ tự theo Access-Control Matrix: kiểm tra quyền rồi mới validate điểm, để mọi lần sửa trái phép đều bị log.
        var enrollment = await db.Enrollments.SingleOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken);
        if (enrollment is null)
        {
            return EnrollmentErrors.NotFound;
        }

        // Môn lấy từ chính enrollment, nên không thể ghép enrollment môn này với môn được phân công khác.
        var course = await db.Courses.AsNoTracking().SingleAsync(c => c.Id == enrollment.CourseId, cancellationToken);
        if (!courseAccess.CanRecordGrade(course))
        {
            return await RejectAsync(enrollment, course, "not_assigned", CourseErrors.NotAssigned, cancellationToken);
        }

        var isNewGrade = enrollment.Grade is null;
        var recorded = enrollment.RecordGrade(request.Score, currentUser.Id, timeProvider.GetUtcNow());
        if (recorded.IsFailure)
        {
            return recorded.Error.Type == ErrorType.Forbidden
                ? await RejectAsync(enrollment, course, "own_enrollment", recorded.Error, cancellationToken)
                : recorded.Error;
        }

        // Không ghi giá trị điểm vào log vì Auditor đọc log nhưng không được xem điểm.
        auditLogger.Add(new AuditEvent(
            isNewGrade ? AuditEventType.GradeCreated : AuditEventType.GradeUpdated,
            AuditResult.Success,
            AuditTargets.Enrollment,
            enrollment.Id.ToString(),
            Details(enrollment, course)));
        await db.SaveChangesAsync(cancellationToken);

        return new GradeDto(enrollment.Id, enrollment.Grade!.Score.Value, enrollment.Grade.RecordedAt);
    }

    private async Task<Error> RejectAsync(
        Enrollment enrollment, Course course, string reason, Error error, CancellationToken cancellationToken)
    {
        await auditLogger.WriteAsync(
            new AuditEvent(
                AuditEventType.GradeModificationRejected,
                AuditResult.Denied,
                AuditTargets.Enrollment,
                enrollment.Id.ToString(),
                $"{Details(enrollment, course)} reason={reason}"),
            cancellationToken);
        return error;
    }

    private static string Details(Enrollment enrollment, Course course) =>
        $"student={enrollment.StudentId} course={course.Code}";
}
