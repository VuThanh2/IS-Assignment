using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class RegistrarAuthorizationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T12_Registrar_EnrollStudentInCourse_Returns201AndLogsEnrollmentCreated()
    {
        var registrar = await LoginAsync("registrar1");

        var response = await registrar.PostAsync("/api/enrollments",
            new { studentId = SeedData.Student2, courseId = SeedData.CourseA });

        AssertStatus(HttpStatusCode.Created, response);
        var enrollmentId = (await ApiClient.JsonAsync(response)).GetProperty("id").GetGuid();
        Assert.Equal(1, await AuditCountAsync("EnrollmentCreated", "registrar1", enrollmentId));
    }

    [Fact]
    public async Task T13_Registrar_ViewGradesReturns200_UpdateGradeReturns403()
    {
        var registrar = await LoginAsync("registrar1");

        var grades = await registrar.GetAsync($"/api/students/{SeedData.Student1}/enrollments");
        AssertStatus(HttpStatusCode.OK, grades);
        var enrollment = Assert.Single((await ApiClient.JsonAsync(grades)).EnumerateArray());
        Assert.Equal(SeedData.Student1CourseAScore, enrollment.GetProperty("score").GetDecimal());

        var update = await registrar.PutAsync($"/api/enrollments/{SeedData.Student1CourseA}/grade", new { score = 1 });
        AssertStatus(HttpStatusCode.Forbidden, update);
        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));
        Assert.Equal(1, await AuditCountAsync("GradeModificationRejected", "registrar1", SeedData.Student1CourseA));
    }

    [Fact]
    public async Task T25_Registrar_RemoveGradedEnrollment_Returns409AndGradeKept()
    {
        var registrar = await LoginAsync("registrar1");

        AssertStatus(HttpStatusCode.Conflict, await registrar.DeleteAsync($"/api/enrollments/{SeedData.Student1CourseA}"));
        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));
    }
}
