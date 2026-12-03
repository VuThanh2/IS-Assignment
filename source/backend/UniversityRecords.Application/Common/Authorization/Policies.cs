using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed record PolicyDefinition(string Name, string Description, IReadOnlyList<RoleName> Roles, string? Scope = null);

/// <summary>
/// Nguồn duy nhất của bảng quyền: Api đăng ký policy từ đây, Auditor đọc lại đúng danh sách này.
/// Mỗi policy ứng với một hoặc vài dòng AC của Access-Control Matrix.
/// </summary>
public static class Policies
{
    public const string ManageUsers = nameof(ManageUsers);
    public const string ViewAccessControl = nameof(ViewAccessControl);
    public const string AccessOwnRecords = nameof(AccessOwnRecords);
    public const string ManageStudentRecords = nameof(ManageStudentRecords);
    public const string ViewStudentGrades = nameof(ViewStudentGrades);
    public const string ViewCourses = nameof(ViewCourses);
    public const string ManageEnrollments = nameof(ManageEnrollments);
    public const string RecordGrades = nameof(RecordGrades);
    public const string ReadAuditLogs = nameof(ReadAuditLogs);

    public static readonly IReadOnlyList<PolicyDefinition> All =
    [
        new(ManageUsers,
            "Create, disable and enable accounts; assign and remove roles (AC-01, AC-02).",
            [RoleName.SystemAdministrator],
            "Not on own account; SystemAdministrator and SecurityAuditor never on the same account."),
        new(ViewAccessControl,
            "View users, role assignments and role permissions (AC-03).",
            [RoleName.SystemAdministrator, RoleName.SecurityAuditor],
            "Read-only."),
        new(AccessOwnRecords,
            "View own profile, enrollments and grades; update own contact information (AC-04, AC-05).",
            [RoleName.Student],
            "Own records only."),
        new(ManageStudentRecords,
            "Search, view, create and update student profiles (AC-06).",
            [RoleName.Registrar]),
        new(ViewStudentGrades,
            "View a student's enrollments and grades (AC-11).",
            [RoleName.Registrar],
            "Read-only."),
        new(ViewCourses,
            "View courses and course rosters with grades (AC-07, AC-08, AC-11).",
            [RoleName.Lecturer, RoleName.Registrar],
            "Lecturer: assigned courses only."),
        new(ManageEnrollments,
            "Enroll students in and remove them from courses (AC-09, AC-10).",
            [RoleName.Registrar],
            "Graded enrollments cannot be removed."),
        new(RecordGrades,
            "Create and update grades (AC-12).",
            [RoleName.Lecturer],
            "Assigned courses only; never own enrollment."),
        new(ReadAuditLogs,
            "Read the security audit log (AC-13).",
            [RoleName.SecurityAuditor],
            "Read-only.")
    ];
}
