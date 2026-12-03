using Microsoft.EntityFrameworkCore;

namespace UniversityRecords.Application;

public sealed class ListAuditLogsQuery(IAppDbContext db)
{
    public async Task<AuditLogPageDto> ExecuteAsync(ListAuditLogsRequest request, CancellationToken cancellationToken)
    {
        var query = db.AuditLogs.AsNoTracking();

        if (request.EventType is { } eventType)
        {
            query = query.Where(l => l.EventType == eventType);
        }

        if (request.From is { } from)
        {
            query = query.Where(l => l.Timestamp >= from.ToUniversalTime());
        }

        if (request.To is { } to)
        {
            query = query.Where(l => l.Timestamp <= to.ToUniversalTime());
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(l => l.Timestamp)
            .ThenByDescending(l => l.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new AuditLogDto(
                l.Id, l.Timestamp, l.ActorUserId, l.ActorUsername, l.EventType, l.TargetType, l.TargetId, l.Result, l.Details))
            .ToListAsync(cancellationToken);

        return new AuditLogPageDto(items, request.Page, request.PageSize, totalCount);
    }
}
