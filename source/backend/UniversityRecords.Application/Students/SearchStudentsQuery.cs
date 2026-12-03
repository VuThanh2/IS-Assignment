using Microsoft.EntityFrameworkCore;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

/// <summary>Tìm theo một phần họ tên hoặc đúng mã SV. Chuỗi tìm kiếm luôn đi qua tham số, không nối vào SQL.</summary>
public sealed class SearchStudentsQuery(IAppDbContext db)
{
    public const int MaxResults = 50;
    private const string LikeEscape = @"\";

    public async Task<List<StudentSummaryDto>> ExecuteAsync(SearchStudentsRequest request, CancellationToken cancellationToken)
    {
        var query = db.StudentProfiles.AsNoTracking();

        var term = request.Search?.Trim() ?? string.Empty;
        if (term.Length > 0)
        {
            var namePattern = $"%{EscapeLikeWildcards(term.ToLowerInvariant())}%";
            var studentCode = StudentCode.Create(term);

            query = studentCode.IsSuccess
                ? query.Where(p => p.StudentCode == studentCode.Value
                                   || EF.Functions.Like(p.FullName.ToLower(), namePattern, LikeEscape))
                : query.Where(p => EF.Functions.Like(p.FullName.ToLower(), namePattern, LikeEscape));
        }

        var rows = await query
            .OrderBy(p => p.FullName)
            .Take(MaxResults)
            .Select(p => new { p.Id, p.StudentCode, p.FullName })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new StudentSummaryDto(r.Id, r.StudentCode.Value, r.FullName)).ToList();
    }

    // Người dùng gõ '%' hoặc '_' thì tìm đúng ký tự đó, không thành wildcard.
    private static string EscapeLikeWildcards(string value) =>
        value.Replace(LikeEscape, LikeEscape + LikeEscape)
            .Replace("%", LikeEscape + "%")
            .Replace("_", LikeEscape + "_");
}
