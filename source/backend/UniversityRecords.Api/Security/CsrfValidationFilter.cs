using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UniversityRecords.Api;

/// <summary>Mọi request thay đổi dữ liệu phải có CSRF token hợp lệ, trừ endpoint đánh dấu [IgnoreAntiforgeryToken].</summary>
internal sealed class CsrfValidationFilter(IAntiforgery antiforgery) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var method = httpContext.Request.Method;
        if (HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method) || HttpMethods.IsTrace(method))
        {
            return;
        }

        if (httpContext.GetEndpoint()?.Metadata.GetMetadata<IgnoreAntiforgeryTokenAttribute>() is not null)
        {
            return;
        }

        if (!await antiforgery.IsRequestValidAsync(httpContext))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Missing or invalid CSRF token."
            })
            { StatusCode = StatusCodes.Status400BadRequest };
        }
    }
}
