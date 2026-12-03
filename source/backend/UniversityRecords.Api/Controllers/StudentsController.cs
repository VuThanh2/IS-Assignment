using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/students")]
public sealed class StudentsController : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Policies.ManageStudentRecords)]
    public async Task<IActionResult> Search(
        [FromQuery] SearchStudentsRequest request, [FromServices] SearchStudentsQuery query, CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(request, cancellationToken));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Policies.ManageStudentRecords)]
    [AuditOnDeny(AuditEventType.RecordAccessDenied, AuditTargets.StudentProfile)]
    public async Task<IActionResult> Get(Guid id, [FromServices] GetStudentQuery query, CancellationToken cancellationToken) =>
        (await query.ExecuteAsync(id, cancellationToken)).ToOk();

    [HttpPost]
    [Authorize(Policy = Policies.ManageStudentRecords)]
    public async Task<IActionResult> Create(
        CreateStudentRequest request, [FromServices] CreateStudentCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(request, cancellationToken)).ToCreated();

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.ManageStudentRecords)]
    [AuditOnDeny(AuditEventType.RecordAccessDenied, AuditTargets.StudentProfile)]
    public async Task<IActionResult> Update(
        Guid id, UpdateStudentRequest request, [FromServices] UpdateStudentCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, request, cancellationToken)).ToOk();

    [HttpGet("{id:guid}/enrollments")]
    [Authorize(Policy = Policies.ViewStudentGrades)]
    [AuditOnDeny(AuditEventType.RecordAccessDenied, AuditTargets.StudentProfile)]
    public async Task<IActionResult> GetEnrollments(
        Guid id, [FromServices] GetStudentEnrollmentsQuery query, CancellationToken cancellationToken) =>
        (await query.ExecuteAsync(id, cancellationToken)).ToOk();
}
