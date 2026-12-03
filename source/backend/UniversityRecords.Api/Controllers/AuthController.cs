using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;
using UniversityRecords.Infrastructure;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    // Không cần CSRF token: chưa có session để bị lạm dụng, và body JSON không gửi được từ form của site khác.
    [HttpPost("login")]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Login(
        LoginRequest request, [FromServices] LoginCommand login, CancellationToken cancellationToken)
    {
        var result = await login.ExecuteAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var user = result.Value;
        var principal = SessionPrincipal.Create(user.Id, user.Username, user.Roles, CookieAuthenticationSetup.Scheme);

        await HttpContext.SignInWithNewSessionAsync(principal);
        HttpContext.IssueCsrfToken();

        return Ok(user);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromServices] LogoutCommand logout, CancellationToken cancellationToken)
    {
        await logout.ExecuteAsync(cancellationToken);
        await HttpContext.SignOutAsync(CookieAuthenticationSetup.Scheme);
        HttpContext.ClearCsrfToken();
        return NoContent();
    }

    // SPA gọi khi tải lại trang: vừa lấy thông tin user vừa nhận lại CSRF token.
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me([FromServices] GetMeQuery query, CancellationToken cancellationToken)
    {
        var result = await query.ExecuteAsync(cancellationToken);
        if (result.IsSuccess)
        {
            HttpContext.IssueCsrfToken();
        }

        return result.ToOk();
    }
}
