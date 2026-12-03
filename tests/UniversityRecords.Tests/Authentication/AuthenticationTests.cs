using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

public sealed class AuthenticationTests(TestWebAppFactory app) : IntegrationTest(app)
{
    [Fact]
    public async Task T01_Student_LoginWithValidCredentials_Returns200AndSecureSessionCookie()
    {
        var response = await Anonymous().LoginAsync("student1");

        AssertStatus(HttpStatusCode.OK, response);
        var session = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("__Host-session="));
        Assert.Contains("httponly", session, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", session, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", session, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, await AuditCountAsync("LoginSucceeded", "student1"));
    }

    [Fact]
    public async Task T02_LoginWithWrongPasswordOrUnknownUser_Returns401WithSameMessage()
    {
        var wrongPassword = await Anonymous().LoginAsync("student1", "wrong-password");
        var unknownUser = await Anonymous().LoginAsync("nobody", SeedData.Password);

        AssertStatus(HttpStatusCode.Unauthorized, wrongPassword);
        AssertStatus(HttpStatusCode.Unauthorized, unknownUser);
        Assert.Equal(await ErrorOf(wrongPassword), await ErrorOf(unknownUser));
        Assert.Equal(1, await AuditCountAsync("LoginFailed", "student1"));
        Assert.Equal(1, await AuditCountAsync("LoginFailed", "nobody"));
    }

    [Fact]
    public async Task T03_DisabledAccount_LoginWithCorrectPassword_Returns401WithSameMessage()
    {
        var disabled = await Anonymous().LoginAsync("disabled1");
        var wrongPassword = await Anonymous().LoginAsync("student1", "wrong-password");

        AssertStatus(HttpStatusCode.Unauthorized, disabled);
        Assert.Equal(await ErrorOf(wrongPassword), await ErrorOf(disabled));
    }

    [Fact]
    public async Task T04_Student_ReuseCookieAfterLogout_Returns401()
    {
        var student = await LoginAsync("student1");
        var oldCookie = student.CookieHeader;

        AssertStatus(HttpStatusCode.NoContent, await student.PostAsync("/api/auth/logout"));

        var replay = Anonymous();
        replay.Http.DefaultRequestHeaders.Add("Cookie", oldCookie);
        AssertStatus(HttpStatusCode.Unauthorized, await replay.GetAsync("/api/me/profile"));
        Assert.Equal(1, await AuditCountAsync("Logout", "student1"));
    }

    [Fact]
    public async Task T05_Seed_PasswordsAreStoredAsPbkdf2Hashes()
    {
        var hashes = await App.ColumnAsync("SELECT password_hash FROM users");

        Assert.Equal(9, hashes.Count);
        // ASP.NET Identity V3: PBKDF2-HMAC-SHA512, 100.000 vòng, salt riêng nên không hash nào trùng nhau.
        Assert.All(hashes, hash => Assert.StartsWith("AQAAAAIAAYagAAAAE", hash));
        Assert.DoesNotContain(hashes, hash => hash.Contains(SeedData.Password));
        Assert.Equal(hashes.Count, hashes.Distinct().Count());
    }

    [Fact]
    public async Task T21_Admin_DisableLoggedInStudent_StudentsNextRequestReturns401()
    {
        var student = await LoginAsync("student2");
        AssertStatus(HttpStatusCode.OK, await student.GetAsync("/api/me/profile"));

        var admin = await LoginAsync("admin1");
        AssertStatus(HttpStatusCode.NoContent, await admin.PostAsync($"/api/users/{SeedData.Student2}/disable"));

        AssertStatus(HttpStatusCode.Unauthorized, await student.GetAsync("/api/me/profile"));
        Assert.Equal(1, await AuditCountAsync("UserDisabled", "admin1", SeedData.Student2));
    }

    [Fact]
    public async Task T27_Lecturer_UpdateGradeWithoutValidCsrfToken_Returns400AndGradeUnchanged()
    {
        var lecturer = await LoginAsync("lecturer1");
        var url = $"/api/enrollments/{SeedData.Student1CourseA}/grade";

        lecturer.UseCsrfToken(null);
        AssertStatus(HttpStatusCode.BadRequest, await lecturer.PutAsync(url, new { score = 9 }));

        lecturer.UseCsrfToken("forged-token");
        AssertStatus(HttpStatusCode.BadRequest, await lecturer.PutAsync(url, new { score = 9 }));

        Assert.Equal(SeedData.Student1CourseAScore, await ScoreAsync(SeedData.Student1CourseA));
    }

    // Chống session fixation: cookie handler mặc định sẽ gia hạn session cũ thay vì tạo session mới.
    [Fact]
    public async Task Login_WhileHoldingAnotherSession_IssuesNewSessionAndRevokesOldOne()
    {
        var client = await LoginAsync("student1");
        var oldSession = client.Cookie("__Host-session");

        AssertStatus(HttpStatusCode.OK, await client.LoginAsync("lecturer1"));

        var me = await ApiClient.JsonAsync(await client.GetAsync("/api/auth/me"));
        Assert.Equal("lecturer1", me.GetProperty("username").GetString());
        var replay = Anonymous();
        replay.Http.DefaultRequestHeaders.Add("Cookie", $"__Host-session={oldSession}");
        AssertStatus(HttpStatusCode.Unauthorized, await replay.GetAsync("/api/auth/me"));
    }

    // Session phải hết hạn cả khi không hoạt động lẫn khi quá thời hạn tuyệt đối 8 giờ (TH-03).
    [Theory]
    [InlineData("expires_at = now() - interval '1 minute'")]
    [InlineData("created_at = now() - interval '9 hours'")]
    public async Task ExpiredSession_Returns401(string expiry)
    {
        var student = await LoginAsync("student1");
        await App.ExecuteAsOwnerAsync($"UPDATE user_sessions SET {expiry}");

        AssertStatus(HttpStatusCode.Unauthorized, await student.GetAsync("/api/me/profile"));
    }

    private static async Task<string> ErrorOf(HttpResponseMessage response)
    {
        var body = await ApiClient.JsonAsync(response);
        return $"{body.GetProperty("title").GetString()}|{body.GetProperty("code").GetString()}";
    }
}
