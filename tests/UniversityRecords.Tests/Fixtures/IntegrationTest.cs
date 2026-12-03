using System.Net;
using Xunit;

namespace UniversityRecords.Tests;

/// <summary>Mỗi test bắt đầu từ đúng dữ liệu seed, nên chạy lại luôn cho cùng kết quả.</summary>
public abstract class IntegrationTest(TestWebAppFactory app) : IAsyncLifetime
{
    protected TestWebAppFactory App { get; } = app;

    public async ValueTask InitializeAsync() => await App.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    protected ApiClient Anonymous() => App.CreateApiClient();

    protected async Task<ApiClient> LoginAsync(string username)
    {
        var client = App.CreateApiClient();
        AssertStatus(HttpStatusCode.OK, await client.LoginAsync(username));
        return client;
    }

    protected Task<decimal?> ScoreAsync(Guid enrollmentId) =>
        App.ScalarAsync<decimal?>("SELECT score FROM grades WHERE enrollment_id = $1", enrollmentId);

    /// <summary>Số dòng audit log khớp event, actor và (nếu có) target.</summary>
    protected async Task<long> AuditCountAsync(string eventType, string? actor = null, object? targetId = null) =>
        await App.ScalarAsync<long>(
            """
            SELECT count(*) FROM audit_logs
            WHERE event_type = $1 AND ($2 = '' OR actor_username = $2) AND ($3 = '' OR target_id = $3)
            """,
            eventType, actor ?? string.Empty, targetId?.ToString() ?? string.Empty);

    protected static void AssertStatus(HttpStatusCode expected, HttpResponseMessage response) =>
        Assert.True(expected == response.StatusCode,
            $"Expected {(int)expected}, got {(int)response.StatusCode}: {response.Content.ReadAsStringAsync().GetAwaiter().GetResult()}");
}
