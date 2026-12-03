using Microsoft.AspNetCore.Identity;
using UniversityRecords.Application;

namespace UniversityRecords.Infrastructure;

/// <summary>Bọc <see cref="PasswordHasher{TUser}"/> của ASP.NET Identity: PBKDF2-HMAC-SHA512, salt ngẫu nhiên, 100.000 vòng.</summary>
internal sealed class PasswordHasher : IPasswordHasher
{
    private static readonly PasswordHasher<object> Hasher = new();
    private static readonly object AnyUser = new();
    private static readonly string DummyHash = Hasher.HashPassword(AnyUser, Guid.NewGuid().ToString());

    public string Hash(string password) => Hasher.HashPassword(AnyUser, password);

    public bool Verify(string? passwordHash, string password)
    {
        if (passwordHash is null)
        {
            Hasher.VerifyHashedPassword(AnyUser, DummyHash, password);
            return false;
        }

        try
        {
            return Hasher.VerifyHashedPassword(AnyUser, passwordHash, password) != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
