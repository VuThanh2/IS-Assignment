using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UniversityRecords.Infrastructure;

/// <summary>
/// Chỉ cho <c>dotnet ef</c> sinh migration và schema.sql. App không chạy migration lúc khởi động
/// vì <c>app_user</c> không có quyền DDL; việc sinh script không kết nối DB nên không cần mật khẩu.
/// </summary>
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>();
        DependencyInjection.ConfigureDbContext(options, "Host=localhost;Database=university_records");
        return new AppDbContext(options.Options);
    }
}
