using Microsoft.EntityFrameworkCore;

namespace UniversityRecords.Application;

/// <summary>Truy vấn hồ sơ / điểm dùng chung cho Student (dữ liệu của mình) và Registrar.</summary>
internal static class StudentRecordQueries
{
    public static async Task<StudentProfileDto?> FindStudentProfileAsync(
        this IAppDbContext db, Guid studentId, CancellationToken cancellationToken)
    {
        var row = await (
                from profile in db.StudentProfiles.AsNoTracking()
                join user in db.Users.AsNoTracking() on profile.Id equals user.Id
                where profile.Id == studentId
                select new { Profile = profile, user.Username })
            .SingleOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new StudentProfileDto(
                row.Profile.Id,
                row.Username.Value,
                row.Profile.StudentCode.Value,
                row.Profile.FullName,
                ContactInfoDto.From(row.Profile.ContactInfo));
    }

    public static async Task<List<StudentEnrollmentDto>> ListStudentEnrollmentsAsync(
        this IAppDbContext db, Guid studentId, CancellationToken cancellationToken)
    {
        var rows = await (
                from enrollment in db.Enrollments.AsNoTracking()
                join course in db.Courses.AsNoTracking() on enrollment.CourseId equals course.Id
                where enrollment.StudentId == studentId
                orderby course.Code
                select new { enrollment.Id, enrollment.CourseId, course.Code, course.Name, enrollment.EnrolledAt, enrollment.Grade })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new StudentEnrollmentDto(
                r.Id, r.CourseId, r.Code, r.Name, r.EnrolledAt, r.Grade?.Score.Value, r.Grade?.RecordedAt))
            .ToList();
    }
}
