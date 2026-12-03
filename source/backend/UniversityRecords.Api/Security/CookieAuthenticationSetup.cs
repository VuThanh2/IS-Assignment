using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace UniversityRecords.Api;

internal static class CookieAuthenticationSetup
{
    public const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    // Không hoạt động quá 30 phút thì hết hạn; DbSessionStore còn giới hạn tuyệt đối 8 giờ.
    private static readonly TimeSpan IdleTimeout = TimeSpan.FromMinutes(30);

    public static IServiceCollection AddCookieSessionAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(Scheme).AddCookie(Scheme, options =>
        {
            // __Host-: trình duyệt chỉ nhận cookie khi Secure, Path=/ và không có Domain.
            options.Cookie.Name = "__Host-session";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.Path = "/";
            options.ExpireTimeSpan = IdleTimeout;
            options.SlidingExpiration = true;

            // API trả status code thay vì redirect sang trang login.
            options.Events.OnRedirectToLogin = context => WriteStatus(context.Response, StatusCodes.Status401Unauthorized);
            options.Events.OnRedirectToAccessDenied = context => WriteStatus(context.Response, StatusCodes.Status403Forbidden);
        });

        // Cookie chỉ mang session key; ticket nằm ở bảng user_sessions.
        services.AddOptions<CookieAuthenticationOptions>(Scheme)
            .Configure<ITicketStore>((options, store) => options.SessionStore = store);

        return services;
    }

    /// <summary>
    /// Đăng nhập luôn tạo session key mới. Cookie handler của request này đã nạp session cũ (nếu có) và khi
    /// SignIn sẽ gia hạn đúng key đó, tức session fixation; nên xóa session cũ rồi SignIn bằng handler mới.
    /// </summary>
    public static async Task SignInWithNewSessionAsync(this HttpContext context, ClaimsPrincipal principal)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            await context.SignOutAsync(Scheme);
        }

        var requestServices = context.RequestServices;
        await using var scope = requestServices.GetRequiredService<IServiceScopeFactory>().CreateAsyncScope();
        context.RequestServices = scope.ServiceProvider;
        try
        {
            await context.SignInAsync(Scheme, principal);
        }
        finally
        {
            context.RequestServices = requestServices;
        }

        context.User = principal;
    }

    private static Task WriteStatus(HttpResponse response, int statusCode)
    {
        response.StatusCode = statusCode;
        return Task.CompletedTask;
    }
}
