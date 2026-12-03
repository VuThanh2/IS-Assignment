using System.Text.Json.Serialization;
using UniversityRecords.Api;
using UniversityRecords.Application;
using UniversityRecords.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Request hợp lệ lớn nhất chỉ vài KB.
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 64 * 1024);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCookieSessionAuthentication();
builder.Services.AddCsrfProtection();
builder.Services.AddAuthorizationPolicies();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add<ValidationFilter>();
        options.Filters.Add<CsrfValidationFilter>();
    })
    .AddJsonOptions(options =>
    {
        var json = options.JsonSerializerOptions;
        json.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        // Thiếu field bắt buộc hoặc gửi null cho field không-null → 400, thay vì âm thầm thành 0 / Student / null.
        json.RespectRequiredConstructorParameters = true;
        json.RespectNullableAnnotations = true;
    })
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = ValidationFilter.InvalidModelStateResponse);

var app = builder.Build();

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Route /api không tồn tại trả 404 thay vì rơi xuống index.html của SPA.
app.Map("/api/{**path}", () => Results.NotFound()).AllowAnonymous();
app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();
