namespace UniversityRecords.Domain;

public enum AuditResult
{
    Success,

    /// <summary>Sai thông tin đăng nhập.</summary>
    Failure,

    /// <summary>Thiếu quyền hoặc ngoài scope.</summary>
    Denied
}
