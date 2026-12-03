using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace UniversityRecords.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<CourseAccessPolicy>();

        // Đăng ký mọi use case theo quy ước tên, để không use case nào bị quên.
        foreach (var useCase in assembly.GetTypes().Where(IsUseCase))
        {
            services.AddScoped(useCase);
        }

        return services;
    }

    private static bool IsUseCase(Type type) =>
        type is { IsClass: true, IsAbstract: false, IsPublic: true }
        && (type.Name.EndsWith("Command", StringComparison.Ordinal) || type.Name.EndsWith("Query", StringComparison.Ordinal));
}
