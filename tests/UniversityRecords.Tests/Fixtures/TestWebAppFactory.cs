using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using DotNet.Testcontainers.Builders;
using Testcontainers.PostgreSql;
using UniversityRecords.Tests;
using Xunit;

[assembly: AssemblyFixture(typeof(TestWebAppFactory))]

namespace UniversityRecords.Tests;

/// <summary>
/// API thật (môi trường Production) trên PostgreSQL trong Docker, khởi tạo bằng chính các script trong database/.
/// API kết nối bằng app_user như khi chạy thật; tài khoản owner chỉ dùng để reset và kiểm tra dữ liệu.
/// </summary>
public sealed class TestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string AppUserPassword = "app-user-test-password";
    private const string InitDirectory = "/docker-entrypoint-initdb.d/";

    private static readonly string DatabaseDirectory = Path.Combine(AppContext.BaseDirectory, "database");

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("university_records")
        .WithUsername("postgres")
        .WithPassword("owner-test-password")
        .WithEnvironment("APP_DB_PASSWORD", AppUserPassword)
        .WithResourceMapping(ReadScript("create-app-user.sh"), FilePath.Of(InitDirectory + "01-create-app-user.sh"))
        .WithResourceMapping(ReadScript("schema.sql"), FilePath.Of(InitDirectory + "02-schema.sql"))
        .WithResourceMapping(ReadScript("seed-data.sql"), FilePath.Of(InitDirectory + "03-seed-data.sql"))
        .Build();

    public string AppUserConnectionString =>
        new NpgsqlConnectionStringBuilder(_database.GetConnectionString())
        {
            Username = "app_user",
            Password = AppUserPassword
        }.ConnectionString;

    public async ValueTask InitializeAsync() => await _database.StartAsync();

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:Default", AppUserConnectionString);
        // Nạp NoPolicyController của project test để kiểm tra fallback policy.
        builder.ConfigureServices(services =>
            services.AddControllers().AddApplicationPart(typeof(TestWebAppFactory).Assembly));
    }

    public ApiClient CreateApiClient(WebApplicationFactory<Program>? factory = null)
    {
        var cookies = new CookieContainer();
        var http = (factory ?? this).CreateDefaultClient(ApiClient.BaseAddress, new CookieContainerHandler(cookies));
        return new ApiClient(http, cookies);
    }

    public async Task ResetDatabaseAsync()
    {
        await ExecuteAsOwnerAsync("TRUNCATE users, courses, audit_logs, user_sessions RESTART IDENTITY CASCADE;");
        await ExecuteAsOwnerAsync(await File.ReadAllTextAsync(Path.Combine(DatabaseDirectory, "seed-data.sql")));
    }

    public Task ExecuteAsOwnerAsync(string sql, params object[] parameters) =>
        ExecuteAsync(_database.GetConnectionString(), sql, parameters);

    public Task ExecuteAsAppUserAsync(string sql) => ExecuteAsync(AppUserConnectionString, sql, []);

    public async Task<T?> ScalarAsync<T>(string sql, params object[] parameters)
    {
        await using var connection = new NpgsqlConnection(_database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = CreateCommand(connection, sql, parameters);
        var value = await command.ExecuteScalarAsync();
        return value is null or DBNull ? default : (T)value;
    }

    public async Task<List<string>> ColumnAsync(string sql, params object[] parameters)
    {
        await using var connection = new NpgsqlConnection(_database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = CreateCommand(connection, sql, parameters);
        await using var reader = await command.ExecuteReaderAsync();
        var values = new List<string>();
        while (await reader.ReadAsync())
        {
            values.Add(reader.GetValue(0).ToString()!);
        }
        return values;
    }

    private static async Task ExecuteAsync(string connectionString, string sql, object[] parameters)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = CreateCommand(connection, sql, parameters);
        await command.ExecuteNonQueryAsync();
    }

    // Tham số vị trí $1, $2... để cả code test cũng không nối chuỗi vào SQL.
    private static NpgsqlCommand CreateCommand(NpgsqlConnection connection, string sql, object[] parameters)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var parameter in parameters)
        {
            command.Parameters.Add(new NpgsqlParameter { Value = parameter });
        }
        return command;
    }

    private static byte[] ReadScript(string fileName) => File.ReadAllBytes(Path.Combine(DatabaseDirectory, fileName));
}
