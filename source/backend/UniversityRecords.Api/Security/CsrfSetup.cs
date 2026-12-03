using Microsoft.AspNetCore.Antiforgery;

namespace UniversityRecords.Api;

/// <summary>
/// Double-submit: cookie <c>XSRF-TOKEN</c> (JS đọc được) phải được gửi lại qua header <c>X-XSRF-TOKEN</c>.
/// Token gắn với user id nên token của session trước không dùng được cho session sau.
/// </summary>
internal static class CsrfSetup
{
    public const string HeaderName = "X-XSRF-TOKEN";
    public const string RequestTokenCookieName = "XSRF-TOKEN";

    public static IServiceCollection AddCsrfProtection(this IServiceCollection services) =>
        services.AddAntiforgery(options =>
        {
            options.HeaderName = HeaderName;
            options.Cookie.Name = "__Host-antiforgery";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.Path = "/";
            // SecurityHeadersMiddleware đã đặt X-Frame-Options.
            options.SuppressXFrameOptionsHeader = true;
        });

    /// <summary>Gọi sau khi <see cref="HttpContext.User"/> là user của session hiện tại.</summary>
    public static void IssueCsrfToken(this HttpContext context)
    {
        var tokens = context.RequestServices.GetRequiredService<IAntiforgery>().GetAndStoreTokens(context);
        context.Response.Cookies.Append(RequestTokenCookieName, tokens.RequestToken!, RequestTokenCookieOptions());
    }

    public static void ClearCsrfToken(this HttpContext context) =>
        context.Response.Cookies.Delete(RequestTokenCookieName, RequestTokenCookieOptions());

    private static CookieOptions RequestTokenCookieOptions() => new()
    {
        HttpOnly = false,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/"
    };
}
