using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Application;

namespace UniversityRecords.Api;

[ApiController]
[Route("api/access-control")]
[Authorize(Policy = Policies.ViewAccessControl)]
public sealed class AccessControlController : ControllerBase
{
    [HttpGet("policies")]
    public IActionResult GetPolicies([FromServices] GetPoliciesQuery query) => Ok(query.Execute());
}
