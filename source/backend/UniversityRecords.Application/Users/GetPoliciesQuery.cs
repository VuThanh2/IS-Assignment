namespace UniversityRecords.Application;

/// <summary>Quyền khai báo trong code; role assignment của từng user xem qua <see cref="ListUsersQuery"/>.</summary>
public sealed class GetPoliciesQuery
{
    public IReadOnlyList<PolicyDefinition> Execute() => Policies.All;
}
