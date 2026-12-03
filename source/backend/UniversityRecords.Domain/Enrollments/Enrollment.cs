namespace UniversityRecords.Domain;

public sealed class Enrollment
{
    private Enrollment()
    {
    }

    public Guid Id { get; private set; }

    public Guid StudentId { get; private set; }

    public Guid CourseId { get; private set; }

    public DateTimeOffset EnrolledAt { get; private set; }

    /// <summary><c>null</c> khi chưa chấm. Không có method xóa Grade.</summary>
    public Grade? Grade { get; private set; }

    public static Enrollment Create(Guid studentId, Guid courseId, DateTimeOffset enrolledAt) => new()
    {
        Id = Guid.CreateVersion7(),
        StudentId = studentId,
        CourseId = courseId,
        EnrolledAt = enrolledAt
    };

    /// <summary>
    /// Tạo mới hoặc cập nhật điểm. Kiểm tra quyền (tự chấm) trước, validate điểm sau.
    /// Kiểm tra môn được phân công nằm ở Application.
    /// </summary>
    public Result RecordGrade(decimal score, Guid lecturerId, DateTimeOffset recordedAt)
    {
        if (lecturerId == StudentId)
        {
            return EnrollmentErrors.CannotGradeOwnEnrollment;
        }

        var validScore = Score.Create(score);
        if (validScore.IsFailure)
        {
            return validScore.Error;
        }

        if (Grade is null)
        {
            Grade = Grade.Create(validScore.Value, lecturerId, recordedAt);
        }
        else
        {
            Grade.Update(validScore.Value, lecturerId, recordedAt);
        }

        return Result.Success();
    }

    // Chặn Registrar xóa điểm gián tiếp bằng cách hủy ghi danh.
    public Result EnsureCanBeRemoved() => Grade is null ? Result.Success() : EnrollmentErrors.AlreadyGraded;
}
