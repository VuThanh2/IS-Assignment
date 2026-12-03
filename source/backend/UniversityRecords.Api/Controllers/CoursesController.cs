using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/courses")]
[Authorize(Policy = Policies.ViewCourses)]
public sealed class CoursesController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromServices] ListCoursesQuery query, CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(cancellationToken));

    // Policy chỉ kiểm tra role; Lecturer có được phân công môn này hay không do use case kiểm tra.
    [HttpGet("{id:guid}/roster")]
    [AuditOnDeny(AuditEventType.RecordAccessDenied, AuditTargets.Course)]
    public async Task<IActionResult> GetRoster(Guid id, [FromServices] GetRosterQuery query, CancellationToken cancellationToken) =>
        (await query.ExecuteAsync(id, cancellationToken)).ToOk();
}
