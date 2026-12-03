using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class AuditorAuthorizationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T14_Auditor_ReadAuditLogsAndPolicies_Returns200()
    {
        await Anonymous().LoginAsync("student1", "wrong-password");
        var auditor = await LoginAsync("auditor1");

        var logs = await auditor.GetAsync("/api/audit-logs");
        var policies = await auditor.GetAsync("/api/access-control/policies");

        AssertStatus(HttpStatusCode.OK, logs);
        AssertStatus(HttpStatusCode.OK, policies);
        Assert.True((await ApiClient.JsonAsync(logs)).GetProperty("totalCount").GetInt32() >= 2);
        Assert.Equal(9, (await ApiClient.JsonAsync(policies)).GetArrayLength());
    }

    [Fact]
    public async Task T15_Auditor_UpdateStudentProfile_Returns403AndProfileUnchanged()
    {
        var auditor = await LoginAsync("auditor1");

        var response = await auditor.PutAsync($"/api/students/{SeedData.Student1}",
            new { studentCode = "523K0001", fullName = "Hacked", contactInfo = new { email = "h@x.io" } });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Equal("Nguyen Van An", await App.ScalarAsync<string>(
            "SELECT full_name FROM student_profiles WHERE id = $1", SeedData.Student1));
    }
}
