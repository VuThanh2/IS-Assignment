using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public interface IAppDbContext
{
    DbSet<User> Users { get; }

    DbSet<StudentProfile> StudentProfiles { get; }

    DbSet<Course> Courses { get; }

    DbSet<Enrollment> Enrollments { get; }

    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
