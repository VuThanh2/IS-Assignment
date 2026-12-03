using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Registrar thấy mọi môn; còn lại (Lecturer) chỉ thấy môn được phân công.</summary>
public sealed class ListCoursesQuery(IAppDbContext db, ICurrentUser currentUser)
{
    public async Task<List<CourseDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var query = db.Courses.AsNoTracking();

        if (!currentUser.IsInRole(RoleName.Registrar))
        {
            var lecturerId = currentUser.Id;
            query = query.Where(c => c.Assignments.Any(a => a.LecturerId == lecturerId));
        }

        return await query
            .OrderBy(c => c.Code)
            .Select(c => new CourseDto(c.Id, c.Code, c.Name))
            .ToListAsync(cancellationToken);
    }
}
