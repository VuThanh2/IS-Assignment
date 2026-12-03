using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class InputValidationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T18_SqlInjectionInLoginAndSearch_IsTreatedAsPlainData()
    {
        AssertStatus(HttpStatusCode.Unauthorized, await Anonymous().LoginAsync("' OR '1'='1' --", "x"));

        var registrar = await LoginAsync("registrar1");
        // '%' và '_' phải là ký tự thường, không thành wildcard trả về mọi sinh viên.
        foreach (var term in new[] { "'; DROP TABLE users; --", "%", "_" })
        {
            var response = await registrar.GetAsync("/api/students?search=" + Uri.EscapeDataString(term));
            AssertStatus(HttpStatusCode.OK, response);
            Assert.Empty((await ApiClient.JsonAsync(response)).EnumerateArray());
        }

        Assert.Equal(9L, await App.ScalarAsync<long>("SELECT count(*) FROM users"));
    }

    [Fact]
    public async Task T19_ScriptInAddress_IsStoredAndReturnedVerbatimAsJson()
    {
        const string script = "<script>alert(1)</script>";
        var student = await LoginAsync("student1");
        AssertStatus(HttpStatusCode.OK, await student.PutAsync("/api/me/contact",
            new { email = "student1@student.tdtu.edu.vn", address = script }));

        var registrar = await LoginAsync("registrar1");
        var response = await registrar.GetAsync($"/api/students/{SeedData.Student1}");

        AssertStatus(HttpStatusCode.OK, response);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(script, (await ApiClient.JsonAsync(response)).GetProperty("contactInfo").GetProperty("address").GetString());
    }

    [Theory]
    [InlineData("""{"score":11}""")]
    [InlineData("""{"score":-1}""")]
    [InlineData("""{"score":"abc"}""")]
    public async Task T26_Lecturer_SubmitInvalidScore_Returns400AndGradeUnchanged(string body)
    {
        var lecturer = await LoginAsync("lecturer1");

        var response = await lecturer.PutJsonAsync($"/api/enrollments/{SeedData.Student1CourseA}/grade", body);

        AssertStatus(HttpStatusCode.BadRequest, response);
        Assert.DoesNotContain("System.", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));
    }

    // Thiếu field bắt buộc từng bị bind thành giá trị mặc định: điểm thành 0, role thành Student.
    [Fact]
    public async Task MissingRequiredJsonField_Returns400InsteadOfDefaultValue()
    {
        var lecturer = await LoginAsync("lecturer1");
        AssertStatus(HttpStatusCode.BadRequest, await lecturer.PutJsonAsync($"/api/enrollments/{SeedData.Student1CourseA}/grade", "{}"));
        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));

        var admin = await LoginAsync("admin1");
        AssertStatus(HttpStatusCode.BadRequest, await admin.PostJsonAsync($"/api/users/{SeedData.Auditor1}/roles", "{}"));
        Assert.Equal(1L, await App.ScalarAsync<long>("SELECT count(*) FROM user_roles WHERE user_id = $1", SeedData.Auditor1));
    }
}
