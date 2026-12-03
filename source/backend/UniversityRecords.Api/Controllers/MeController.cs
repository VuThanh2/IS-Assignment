using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;

namespace UniversityRecords.Api;

/// <summary>Không nhận student id từ request: use case lấy id từ session.</summary>
[ApiController]
[Route("api/me")]
[Authorize(Policy = Policies.AccessOwnRecords)]
public sealed class MeController : ControllerBase
{
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile([FromServices] GetMyProfileQuery query, CancellationToken cancellationToken) =>
        (await query.ExecuteAsync(cancellationToken)).ToOk();

    [HttpGet("enrollments")]
    public async Task<IActionResult> GetEnrollments(
        [FromServices] GetMyEnrollmentsQuery query, CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(cancellationToken));

    [HttpPut("contact")]
    public async Task<IActionResult> UpdateContact(
        ContactInfoDto request, [FromServices] UpdateMyContactCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(request, cancellationToken)).ToOk();
}
