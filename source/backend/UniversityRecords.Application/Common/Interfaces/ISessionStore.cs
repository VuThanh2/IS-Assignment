namespace UniversityRecords.Application;

public interface ISessionStore
{
    Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken);
}
