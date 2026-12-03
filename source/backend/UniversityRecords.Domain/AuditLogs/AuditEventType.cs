namespace UniversityRecords.Domain;

public enum AuditEventType
{
    LoginSucceeded,
    LoginFailed,
    Logout,
    UserCreated,
    UserDisabled,
    UserEnabled,
    RoleAssigned,
    RoleRemoved,
    GradeCreated,
    GradeUpdated,
    GradeModificationRejected,
    RecordAccessDenied,
    AccessDenied,
    EnrollmentCreated,
    EnrollmentRemoved
}
