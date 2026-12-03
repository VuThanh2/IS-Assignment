using System.Net;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using UniversityRecords.Application;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class InformationLeakageTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T30_Production_ResponsesExposeNoHashStackTraceOrSql()
    {
        var admin = await LoginAsync("admin1");
        var users = await (await admin.GetAsync("/api/users")).Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotContain("hash", users, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("AQAAAA", users);

        const string secret = "SELECT * FROM users; Host=db;Password=s3cr3t";
        await using var broken = App.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddScoped<IAppDbContext>(_ => throw new InvalidOperationException(secret))));

        var response = await App.CreateApiClient(broken).LoginAsync("student1");

        AssertStatus(HttpStatusCode.InternalServerError, response);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("An unexpected error occurred.", body);
        foreach (var leak in new[] { "SELECT", "Password", "InvalidOperationException", " at ", "UniversityRecords" })
        {
            Assert.DoesNotContain(leak, body, StringComparison.OrdinalIgnoreCase);
        }
    }

    // CSP / chống clickjacking là lớp thứ hai cho XSS (TH-09); no-store để dữ liệu cá nhân không nằm trong cache.
    [Fact]
    public async Task ApiResponses_CarrySecurityHeaders()
    {
        var student = await LoginAsync("student1");

        var response = await student.GetAsync("/api/me/profile");

        Assert.Contains("frame-ancestors 'none'", response.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
    }
}
