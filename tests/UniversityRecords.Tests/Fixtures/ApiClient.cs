using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace UniversityRecords.Tests;

/// <summary>Client như một trình duyệt: giữ cookie và gửi lại CSRF token qua header như frontend.</summary>
public sealed class ApiClient(HttpClient http, CookieContainer cookies)
{
    public static readonly Uri BaseAddress = new("https://localhost");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public HttpClient Http { get; } = http;

    public string? Cookie(string name) => cookies.GetCookies(BaseAddress)[name]?.Value;

    public string CookieHeader => cookies.GetCookieHeader(BaseAddress);

    public async Task<HttpResponseMessage> LoginAsync(string username, string password = SeedData.Password)
    {
        var response = await Http.PostAsJsonAsync("/api/auth/login", new { username, password }, Ct);
        UseCsrfToken(Cookie("XSRF-TOKEN"));
        return response;
    }

    public void UseCsrfToken(string? token)
    {
        Http.DefaultRequestHeaders.Remove("X-XSRF-TOKEN");
        if (token is not null)
        {
            Http.DefaultRequestHeaders.Add("X-XSRF-TOKEN", token);
        }
    }

    public Task<HttpResponseMessage> GetAsync(string url) => Http.GetAsync(url, Ct);

    public Task<HttpResponseMessage> PostAsync(string url, object? body = null) =>
        Http.PostAsync(url, body is null ? null : JsonContent.Create(body), Ct);

    public Task<HttpResponseMessage> PutAsync(string url, object body) => Http.PutAsync(url, JsonContent.Create(body), Ct);

    /// <summary>Gửi JSON nguyên văn, cho input sai kiểu hoặc thiếu field.</summary>
    public Task<HttpResponseMessage> PutJsonAsync(string url, string json) =>
        Http.PutAsync(url, new StringContent(json, Encoding.UTF8, "application/json"), Ct);

    public Task<HttpResponseMessage> PostJsonAsync(string url, string json) =>
        Http.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"), Ct);

    public Task<HttpResponseMessage> DeleteAsync(string url) => Http.DeleteAsync(url, Ct);

    public static async Task<JsonElement> JsonAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync(Ct)).RootElement;
}
