using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UniversityRecords.Api;

/// <summary>Chạy FluentValidation cho mọi tham số có validator; lỗi trả 400 kèm tên field (camelCase).</summary>
internal sealed class ValidationFilter : IAsyncActionFilter
{
    private const string InvalidValueMessage = "The value is invalid.";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, string[]>();

        foreach (var argument in context.ActionArguments.Values)
        {
            var validatorType = argument is null ? null : typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (validatorType is null || context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var result = await validator.ValidateAsync(new ValidationContext<object>(argument!), context.HttpContext.RequestAborted);
            foreach (var field in result.Errors.GroupBy(e => ToFieldName(e.PropertyName)))
            {
                errors[field.Key] = field.Select(e => e.ErrorMessage).Distinct().ToArray();
            }
        }

        if (errors.Count > 0)
        {
            context.Result = ValidationProblem(errors);
            return;
        }

        await next();
    }

    /// <summary>
    /// Lỗi model binding (JSON sai kiểu, thiếu body...). Thông báo gốc của serializer lộ tên kiểu .NET,
    /// nên chỉ giữ tên field.
    /// </summary>
    public static IActionResult InvalidModelStateResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .Select(entry => ToFieldName(entry.Key))
            .Distinct()
            .ToDictionary(field => field, _ => new[] { InvalidValueMessage });

        return ValidationProblem(errors);
    }

    private static BadRequestObjectResult ValidationProblem(Dictionary<string, string[]> errors) =>
        new(new ValidationProblemDetails(errors) { Status = StatusCodes.Status400BadRequest });

    private static string ToFieldName(string key)
    {
        var path = key.TrimStart('$').TrimStart('.');
        return path.Length == 0
            ? "body"
            : string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
    }
}
