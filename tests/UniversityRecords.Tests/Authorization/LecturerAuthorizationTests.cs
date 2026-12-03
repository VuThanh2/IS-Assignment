using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class LecturerAuthorizationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T09_Lecturer_GetRosterOfAssignedCourse_Returns200WithStudent()
    {
        var lecturer = await LoginAsync("lecturer1");

        var response = await lecturer.GetAsync($"/api/courses/{SeedData.CourseA}/roster");

        AssertStatus(HttpStatusCode.OK, response);
        Assert.Contains((await ApiClient.JsonAsync(response)).GetProperty("students").EnumerateArray(),
            s => s.GetProperty("studentId").GetGuid() == SeedData.Student1);
    }

    [Fact]
    public async Task T10_Lecturer_UpdateGradeInAssignedCourse_Returns200AndLogsGradeUpdated()
    {
        var lecturer = await LoginAsync("lecturer1");

        var response = await lecturer.PutAsync($"/api/enrollments/{SeedData.Student1CourseA}/grade", new { score = 8.5 });

        AssertStatus(HttpStatusCode.OK, response);
        Assert.Equal(8.50m, await ScoreAsync(SeedData.Student1CourseA));
        Assert.Equal(1, await AuditCountAsync("GradeUpdated", "lecturer1", SeedData.Student1CourseA));
    }

    [Fact]
    public async Task T11_Lecturer_UpdateGradeInUnassignedCourse_Returns403AndGradeUnchanged()
    {
        var lecturer = await LoginAsync("lecturer1");

        var response = await lecturer.PutAsync($"/api/enrollments/{SeedData.Student2CourseB}/grade", new { score = 9 });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Null(await ScoreAsync(SeedData.Student2CourseB));
        Assert.Equal(1, await AuditCountAsync("GradeModificationRejected", "lecturer1", SeedData.Student2CourseB));
    }

    [Fact]
    public async Task T24_LecturerStudent_UpdateOwnGrade_Returns403AndGradeUnchanged()
    {
        var lectStudent = await LoginAsync("lectstudent");

        var response = await lectStudent.PutAsync($"/api/enrollments/{SeedData.LectStudentCourseA}/grade", new { score = 10 });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Null(await ScoreAsync(SeedData.LectStudentCourseA));
        Assert.Equal(1, await AuditCountAsync("GradeModificationRejected", "lectstudent", SeedData.LectStudentCourseA));
    }

    // Kiểm tra theo môn được phân công (AC-08) nằm trong use case, không phải policy, nên test riêng.
    [Fact]
    public async Task Lecturer_GetRosterOfUnassignedCourse_Returns403AndLogsRecordAccessDenied()
    {
        var lecturer = await LoginAsync("lecturer1");

        AssertStatus(HttpStatusCode.Forbidden, await lecturer.GetAsync($"/api/courses/{SeedData.CourseB}/roster"));
        Assert.Equal(1, await AuditCountAsync("RecordAccessDenied", "lecturer1", SeedData.CourseB));
    }

    // Flow sửa điểm (Access-Control Matrix): kiểm tra phân công trước validate điểm, để lần sửa trái phép nào cũng bị log.
    [Fact]
    public async Task Lecturer_InvalidScoreInUnassignedCourse_Returns403AndIsLogged()
    {
        var lecturer = await LoginAsync("lecturer1");

        var response = await lecturer.PutAsync($"/api/enrollments/{SeedData.Student2CourseB}/grade", new { score = 11 });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Equal(1, await AuditCountAsync("GradeModificationRejected", "lecturer1", SeedData.Student2CourseB));
    }
}
