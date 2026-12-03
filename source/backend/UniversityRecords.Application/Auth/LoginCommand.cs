using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class LoginCommand(IAppDbContext db, IPasswordHasher passwordHasher, IAuditLogger auditLogger)
{
    // Sai username, sai mật khẩu, tài khoản bị vô hiệu hóa: cùng một lỗi để không lộ username có tồn tại hay không.
    private static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "Invalid username or password.");

    public async Task<Result<CurrentUserDto>> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var username = Username.Create(request.Username);
        var user = username.IsSuccess
            ? await db.Users.SingleOrDefaultAsync(u => u.Username == username.Value, cancellationToken)
            : null;

        // Luôn verify (kể cả khi không có user) để thời gian phản hồi không phân biệt được các trường hợp.
        var passwordMatches = passwordHasher.Verify(user?.PasswordHash, request.Password);

        if (user is null || !passwordMatches || !user.IsActive)
        {
            var reason = user is null || !passwordMatches ? "invalid_credentials" : "account_disabled";
            await auditLogger.WriteAsync(
                new AuditEvent(AuditEventType.LoginFailed, AuditResult.Failure, AuditTargets.User, user?.Id.ToString(), $"reason={reason}")
                {
                    ActorUsername = request.Username
                },
                cancellationToken);
            return InvalidCredentials;
        }

        await auditLogger.WriteAsync(
            new AuditEvent(AuditEventType.LoginSucceeded, AuditResult.Success, AuditTargets.User, user.Id.ToString())
            {
                ActorUserId = user.Id,
                ActorUsername = user.Username.Value
            },
            cancellationToken);

        return CurrentUserDto.From(user);
    }
}
