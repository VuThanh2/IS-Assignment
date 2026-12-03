using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>
/// Kiểm tra theo môn được phân công (resource-based). Scope của role nào áp cho role đó:
/// Registrar xem mọi môn nhưng không chấm điểm; Lecturer chỉ xem / chấm môn được phân công.
/// </summary>
public sealed class CourseAccessPolicy(ICurrentUser currentUser)
{
    public bool CanViewRoster(Course course) =>
        currentUser.IsInRole(RoleName.Registrar) || IsAssignedLecturer(course);

    public bool CanRecordGrade(Course course) => IsAssignedLecturer(course);

    private bool IsAssignedLecturer(Course course) =>
        currentUser.IsInRole(RoleName.Lecturer) && course.IsAssignedTo(currentUser.Id);
}
