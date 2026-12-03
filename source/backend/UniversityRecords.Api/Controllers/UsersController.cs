using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Policies.ViewAccessControl)]
    public async Task<IActionResult> List([FromServices] ListUsersQuery query, CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(cancellationToken));

    [HttpPost]
    [Authorize(Policy = Policies.ManageUsers)]
    public async Task<IActionResult> Create(
        CreateUserRequest request, [FromServices] CreateUserCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(request, cancellationToken)).ToCreated();

    [HttpPost("{id:guid}/disable")]
    [Authorize(Policy = Policies.ManageUsers)]
    public async Task<IActionResult> Disable(
        Guid id, [FromServices] DisableUserCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, cancellationToken)).ToNoContent();

    [HttpPost("{id:guid}/enable")]
    [Authorize(Policy = Policies.ManageUsers)]
    public async Task<IActionResult> Enable(
        Guid id, [FromServices] EnableUserCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, cancellationToken)).ToNoContent();

    [HttpPost("{id:guid}/roles")]
    [Authorize(Policy = Policies.ManageUsers)]
    public async Task<IActionResult> AssignRole(
        Guid id, AssignRoleRequest request, [FromServices] AssignRoleCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, request, cancellationToken)).ToNoContent();

    [HttpDelete("{id:guid}/roles/{role}")]
    [Authorize(Policy = Policies.ManageUsers)]
    public async Task<IActionResult> RemoveRole(
        Guid id, RoleName role, [FromServices] RemoveRoleCommand command, CancellationToken cancellationToken) =>
        (await command.ExecuteAsync(id, role, cancellationToken)).ToNoContent();
}
