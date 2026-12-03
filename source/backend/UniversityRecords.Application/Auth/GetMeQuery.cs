using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Roles trả về chỉ để UI hiển thị menu, không phải control.</summary>
public sealed class GetMeQuery(IAppDbContext db, ICurrentUser currentUser)
{
    public async Task<Result<CurrentUserDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == currentUser.Id, cancellationToken);
        return user is null ? UserErrors.NotFound : CurrentUserDto.From(user);
    }
}
