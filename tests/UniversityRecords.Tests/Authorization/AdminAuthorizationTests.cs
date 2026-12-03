using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class AdminAuthorizationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    // API trả 204 No Content cho thao tác không có dữ liệu trả về.
    [Fact]
    public async Task T16_Admin_AssignLecturerRoleToStudent_SucceedsAndLogsRoleAssigned()
    {
        var admin = await LoginAsync("admin1");

        var response = await admin.PostAsync($"/api/users/{SeedData.Student2}/roles", new { role = "Lecturer" });

        AssertStatus(HttpStatusCode.NoContent, response);
        Assert.Equal(["Lecturer", "Student"], await RolesAsync(SeedData.Student2));
        Assert.Equal(1, await AuditCountAsync("RoleAssigned", "admin1", SeedData.Student2));
    }

    [Fact]
    public async Task T17_Admin_ViewStudentGradesOrRoster_Returns403()
    {
        var admin = await LoginAsync("admin1");

        AssertStatus(HttpStatusCode.Forbidden, await admin.GetAsync($"/api/students/{SeedData.Student1}/enrollments"));
        AssertStatus(HttpStatusCode.Forbidden, await admin.GetAsync($"/api/courses/{SeedData.CourseA}/roster"));
    }

    [Fact]
    public async Task T22_Admin_AssignRoleToSelf_Returns403AndRolesUnchanged()
    {
        var admin = await LoginAsync("admin1");

        var response = await admin.PostAsync($"/api/users/{SeedData.Admin1}/roles", new { role = "Registrar" });

        AssertStatus(HttpStatusCode.Forbidden, response);
        Assert.Equal(["SystemAdministrator"], await RolesAsync(SeedData.Admin1));
        Assert.Equal(1, await AuditCountAsync("AccessDenied", "admin1", SeedData.Admin1));
    }

    [Fact]
    public async Task T23_Admin_AssignAdminRoleToAuditor_Returns409AndRolesUnchanged()
    {
        var admin = await LoginAsync("admin1");

        var response = await admin.PostAsync($"/api/users/{SeedData.Auditor1}/roles", new { role = "SystemAdministrator" });

        AssertStatus(HttpStatusCode.Conflict, response);
        Assert.Equal(["SecurityAuditor"], await RolesAsync(SeedData.Auditor1));
    }

    // Role đọc từ database mỗi request: gỡ role có hiệu lực ngay, không chờ đăng nhập lại.
    [Fact]
    public async Task RemovedRole_TakesEffectOnUsersNextRequest()
    {
        var lectStudent = await LoginAsync("lectstudent");
        AssertStatus(HttpStatusCode.OK, await lectStudent.GetAsync("/api/courses"));

        var admin = await LoginAsync("admin1");
        AssertStatus(HttpStatusCode.NoContent, await admin.DeleteAsync($"/api/users/{SeedData.LectStudent}/roles/Lecturer"));

        AssertStatus(HttpStatusCode.Forbidden, await lectStudent.GetAsync("/api/courses"));
    }

    // Admin tự vô hiệu hóa mình thì hệ thống có thể mất tài khoản quản trị duy nhất.
    [Fact]
    public async Task Admin_DisableOwnAccount_Returns403()
    {
        var admin = await LoginAsync("admin1");

        AssertStatus(HttpStatusCode.Forbidden, await admin.PostAsync($"/api/users/{SeedData.Admin1}/disable"));
        Assert.True(await App.ScalarAsync<bool>("SELECT is_active FROM users WHERE id = $1", SeedData.Admin1));
    }

    private Task<List<string>> RolesAsync(Guid userId) =>
        App.ColumnAsync("SELECT role FROM user_roles WHERE user_id = $1 ORDER BY role", userId);
}
