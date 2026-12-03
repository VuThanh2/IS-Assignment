using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>User của request hiện tại, lấy từ session phía server. Không bao giờ nhận từ request body / URL.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <exception cref="InvalidOperationException">Khi chưa đăng nhập.</exception>
    Guid Id { get; }

    string? Username { get; }

    bool IsInRole(RoleName role);
}
