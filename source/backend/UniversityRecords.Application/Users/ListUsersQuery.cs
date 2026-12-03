using Microsoft.EntityFrameworkCore;

namespace UniversityRecords.Application;

public sealed class ListUsersQuery(IAppDbContext db)
{
    public async Task<List<UserDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var users = await db.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync(cancellationToken);
        return users.Select(UserDto.From).ToList();
    }
}
