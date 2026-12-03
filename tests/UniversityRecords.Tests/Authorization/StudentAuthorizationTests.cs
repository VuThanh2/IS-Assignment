using System.Net;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class StudentAuthorizationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T06_Student_GetMyEnrollments_ReturnsOnlyOwnEnrollments()
    {
        var student = await LoginAsync("student1");

        var response = await student.GetAsync("/api/me/enrollments");

        AssertStatus(HttpStatusCode.OK, response);
        var enrollment = Assert.Single((await ApiClient.JsonAsync(response)).EnumerateArray());
        Assert.Equal(SeedData.Student1CourseA, enrollment.GetProperty("enrollmentId").GetGuid());
    }

    [Fact]
    public async Task T07_Student_GetOtherStudentProfile_Returns403AndLogsRecordAccessDenied()
    {
        var student = await LoginAsync("student1");

        AssertStatus(HttpStatusCode.Forbidden, await student.GetAsync($"/api/students/{SeedData.Student2}"));
        Assert.Equal(1, await AuditCountAsync("RecordAccessDenied", "student1", SeedData.Student2));
    }

    [Fact]
    public async Task T08_Student_UpdateGrade_Returns403AndGradeUnchanged()
    {
        var student = await LoginAsync("student1");

        var response = await student.PutAsync($"/api/enrollments/{SeedData.Student1CourseA}/grade", new { score = 10 });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));
        Assert.Equal(1, await AuditCountAsync("GradeModificationRejected", "student1", SeedData.Student1CourseA));
    }

    // AC-05: request chỉ bind field liên lạc; id, họ tên, mã SV gửi kèm đều bị bỏ qua.
    [Fact]
    public async Task Student_UpdateContactWithIdentityFields_ChangesOnlyOwnContactInfo()
    {
        var student = await LoginAsync("student1");

        var response = await student.PutAsync("/api/me/contact",
            new { email = "new@uni.edu", id = SeedData.Student2, fullName = "Hacked", studentCode = "HACKED00" });

        AssertStatus(HttpStatusCode.OK, response);
        Assert.Equal("new@uni.edu|Nguyen Van An|523K0001", await App.ScalarAsync<string>(
            "SELECT email || '|' || full_name || '|' || student_code FROM student_profiles WHERE id = $1", SeedData.Student1));
        Assert.Equal("student2@student.tdtu.edu.vn", await App.ScalarAsync<string>(
            "SELECT email FROM student_profiles WHERE id = $1", SeedData.Student2));
    }

    // Default-deny: endpoint quên khai báo policy vẫn bị chặn và việc từ chối được ghi log (FR-17).
    [Fact]
    public async Task EndpointWithoutPolicy_IsDeniedByFallbackPolicy()
    {
        AssertStatus(HttpStatusCode.Unauthorized, await Anonymous().GetAsync(NoPolicyController.Route));

        var student = await LoginAsync("student1");
        AssertStatus(HttpStatusCode.Forbidden, await student.GetAsync(NoPolicyController.Route));
        Assert.Equal(1, await AuditCountAsync("AccessDenied", "student1", $"GET {NoPolicyController.Route}"));
    }
}

[ApiController]
[Route(Route)]
public sealed class NoPolicyController : ControllerBase
{
    public const string Route = "/api/test/no-policy";

    [HttpGet]
    public IActionResult Get() => Ok();
}
