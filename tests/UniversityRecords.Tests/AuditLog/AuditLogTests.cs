using System.Net;
using Npgsql;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class AuditLogTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T20_Auditor_FilterGradeModificationRejected_ShowsDeniedEntryWithoutScore()
    {
        var lecturer = await LoginAsync("lecturer1");
        AssertStatus(HttpStatusCode.Forbidden,
            await lecturer.PutAsync($"/api/enrollments/{SeedData.Student2CourseB}/grade", new { score = 3.25 }));

        var auditor = await LoginAsync("auditor1");
        var response = await auditor.GetAsync("/api/audit-logs?eventType=GradeModificationRejected");

        AssertStatus(HttpStatusCode.OK, response);
        var entry = Assert.Single((await ApiClient.JsonAsync(response)).GetProperty("items").EnumerateArray());
        Assert.Equal("lecturer1", entry.GetProperty("actorUsername").GetString());
        Assert.Equal(SeedData.Student2CourseB.ToString(), entry.GetProperty("targetId").GetString());
        Assert.Equal("Denied", entry.GetProperty("result").GetString());
        Assert.DoesNotContain("3.25", entry.GetRawText());
    }

    [Theory]
    [InlineData("UPDATE audit_logs SET details = 'tampered'")]
    [InlineData("DELETE FROM audit_logs")]
    public async Task T28_AppUser_ModifyAuditLogs_PermissionDeniedAndLogUnchanged(string sql)
    {
        await Anonymous().LoginAsync("student1");
        var before = await App.ColumnAsync("SELECT row_to_json(a)::text FROM audit_logs a ORDER BY id");

        var error = await Assert.ThrowsAsync<PostgresException>(() => App.ExecuteAsAppUserAsync(sql));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
        Assert.Equal(before, await App.ColumnAsync("SELECT row_to_json(a)::text FROM audit_logs a ORDER BY id"));
    }

    [Fact]
    public async Task T29_FailedLogin_AuditLogContainsNoPasswordSessionOrConnectionString()
    {
        const string markedPassword = "MARKER-password-7f3c";
        var student = await LoginAsync("student1");
        await Anonymous().LoginAsync("student1", markedPassword);

        var log = string.Join('\n', await App.ColumnAsync("SELECT row_to_json(a)::text FROM audit_logs a"));

        Assert.Equal(1, await AuditCountAsync("LoginFailed", "student1"));
        Assert.DoesNotContain(markedPassword, log);
        Assert.DoesNotContain(student.Cookie("__Host-session")!, log);
        Assert.DoesNotContain("Password=", log, StringComparison.OrdinalIgnoreCase);
    }
}
