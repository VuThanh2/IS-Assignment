using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/enrollments")]
public sealed class EnrollmentsController : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = Policies.ManageEnrollments)]
    public async Task<IActionResult> Create(
        CreateEnrollmentRequest request, [FromServices] CreateEnrollmentCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(request, cancellationToken)).ToCreated();

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.ManageEnrollments)]
    public async Task<IActionResult> Remove(
        Guid id, [FromServices] RemoveEnrollmentCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, cancellationToken)).ToNoContent();

    [HttpPut("{id:guid}/grade")]
    [Authorize(Policy = Policies.RecordGrades)]
    [AuditOnDeny(AuditEventType.GradeModificationRejected, AuditTargets.Enrollment)]
    public async Task<IActionResult> RecordGrade(
        Guid id, RecordGradeRequest request, [FromServices] RecordGradeCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, request, cancellationToken)).ToOk();
}
