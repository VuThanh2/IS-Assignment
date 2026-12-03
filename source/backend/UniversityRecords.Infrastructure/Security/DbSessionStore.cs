using System.Buffers.Text;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UniversityRecords.Application;

namespace UniversityRecords.Infrastructure;

/// <summary>
/// Ticket store của cookie auth: cookie chỉ mang session key, session nằm ở DB nên logout / disable hủy được ngay.
/// Mỗi request dựng lại principal từ DB, nên tài khoản bị disable bị từ chối và role vừa gỡ hết hiệu lực ngay.
/// </summary>
internal sealed class DbSessionStore(IServiceScopeFactory scopeFactory, TimeProvider timeProvider)
    : ITicketStore, ISessionStore
{
    // Giới hạn tuyệt đối, kể cả khi sliding expiration liên tục gia hạn.
    public static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromHours(8);

    private const int KeySizeInBytes = 32;

    public Task<string> StoreAsync(AuthenticationTicket ticket) => StoreAsync(ticket, CancellationToken.None);

    public async Task<string> StoreAsync(AuthenticationTicket ticket, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var session = new UserSession
        {
            Id = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(KeySizeInBytes)),
            UserId = UserIdOf(ticket),
            Ticket = TicketSerializer.Default.Serialize(ticket),
            CreatedAt = now,
            ExpiresAt = ExpiryOf(ticket, now)
        };

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.UserSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);

        // Dọn session đã hết hạn của mọi user, thay cho một job chạy nền.
        var absoluteCutoff = now - AbsoluteLifetime;
        await db.UserSessions
            .Where(s => s.ExpiresAt <= now || s.CreatedAt <= absoluteCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        return session.Id;
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket) => RenewAsync(key, ticket, CancellationToken.None);

    public async Task RenewAsync(string key, AuthenticationTicket ticket, CancellationToken cancellationToken)
    {
        var userId = UserIdOf(ticket);
        var ticketBytes = TicketSerializer.Default.Serialize(ticket);
        var expiresAt = ExpiryOf(ticket, timeProvider.GetUtcNow());

        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var renewed = await db.UserSessions
            .Where(s => s.Id == key && s.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(s => s.Ticket, ticketBytes).SetProperty(s => s.ExpiresAt, expiresAt),
                cancellationToken);

        // Session của user này không được chuyển sang user khác (session fixation): hủy luôn thay vì gia hạn.
        if (renewed == 0)
        {
            await db.UserSessions.Where(s => s.Id == key).ExecuteDeleteAsync(cancellationToken);
        }
    }

    public Task<AuthenticationTicket?> RetrieveAsync(string key) => RetrieveAsync(key, CancellationToken.None);

    public async Task<AuthenticationTicket?> RetrieveAsync(string key, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var session = await db.UserSessions.AsNoTracking().SingleOrDefaultAsync(s => s.Id == key, cancellationToken);
        if (session is null)
        {
            return null;
        }

        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == session.UserId, cancellationToken);
        var ticket = TicketSerializer.Default.Deserialize(session.Ticket);
        if (user is not { IsActive: true } || ticket is null || IsExpired(session))
        {
            await db.UserSessions.Where(s => s.Id == key).ExecuteDeleteAsync(cancellationToken);
            return null;
        }

        var principal = SessionPrincipal.Create(
            user.Id, user.Username.Value, user.Roles.Select(r => r.Role), ticket.AuthenticationScheme);
        return new AuthenticationTicket(principal, ticket.Properties, ticket.AuthenticationScheme);
    }

    public Task RemoveAsync(string key) => RemoveAsync(key, CancellationToken.None);

    public async Task RemoveAsync(string key, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.UserSessions.Where(s => s.Id == key).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.UserSessions.Where(s => s.UserId == userId).ExecuteDeleteAsync(cancellationToken);
    }

    private bool IsExpired(UserSession session)
    {
        var now = timeProvider.GetUtcNow();
        return session.ExpiresAt <= now || session.CreatedAt + AbsoluteLifetime <= now;
    }

    private static DateTimeOffset ExpiryOf(AuthenticationTicket ticket, DateTimeOffset now) =>
        ticket.Properties.ExpiresUtc ?? now + AbsoluteLifetime;

    private static Guid UserIdOf(AuthenticationTicket ticket) =>
        Guid.TryParse(ticket.Principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : throw new InvalidOperationException("Authentication ticket has no user id.");
}
