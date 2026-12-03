using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UniversityRecords.Application;

namespace UniversityRecords.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Connection string đến từ User Secrets (dev) hoặc biến môi trường, không bao giờ từ appsettings.json.
        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'Default' is not configured.");
        }

        services.AddDbContext<AppDbContext>(options => ConfigureDbContext(options, connectionString));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuditLogger, AuditLogger>();

        services.AddSingleton<DbSessionStore>();
        services.AddSingleton<ISessionStore>(sp => sp.GetRequiredService<DbSessionStore>());
        services.AddSingleton<ITicketStore>(sp => sp.GetRequiredService<DbSessionStore>());

        return services;
    }

    // Retry lỗi tạm thời (Postgres restart, kết nối cũ trong pool bị đứt) thay vì trả 500 cho người dùng.
    internal static void ConfigureDbContext(DbContextOptionsBuilder options, string connectionString) =>
        options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure()).UseSnakeCaseNamingConvention();
}
