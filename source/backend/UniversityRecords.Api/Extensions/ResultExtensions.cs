using Microsoft.AspNetCore.Mvc;
using UniversityRecords.Domain;

namespace UniversityRecords.Api;

internal static class ResultExtensions
{
    public static IActionResult ToOk<T>(this Result<T> result) =>
        result.IsSuccess ? new OkObjectResult(result.Value) : result.Error.ToProblem();

    public static IActionResult ToCreated<T>(this Result<T> result) =>
        result.IsSuccess
            ? new ObjectResult(result.Value) { StatusCode = StatusCodes.Status201Created }
            : result.Error.ToProblem();

    public static IActionResult ToNoContent(this Result result) =>
        result.IsSuccess ? new NoContentResult() : result.Error.ToProblem();

    public static IActionResult ToProblem(this Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => throw new ArgumentOutOfRangeException(nameof(error), error.Type, "Unknown error type.")
        };

        var problem = new ProblemDetails { Status = status, Title = error.Message };
        problem.Extensions["code"] = error.Code;
        return new ObjectResult(problem) { StatusCode = status };
    }
}
