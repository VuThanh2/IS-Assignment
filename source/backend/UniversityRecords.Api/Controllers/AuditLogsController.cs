using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;

namespace UniversityRecords.Api;

/// <summary>Chỉ đọc: không có route sửa / xóa audit log.</summary>
[ApiController]
[Route("api/audit-logs")]
[Authorize(Policy = Policies.ReadAuditLogs)]
public sealed class AuditLogsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] ListAuditLogsRequest request, [FromServices] ListAuditLogsQuery query, CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(request, cancellationToken));
}
