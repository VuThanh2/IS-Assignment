namespace UniversityRecords.Application;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <param name="passwordHash">
    /// <c>null</c> khi username không tồn tại: vẫn tốn thời gian như kiểm tra thật
    /// để không lộ username qua thời gian phản hồi, và luôn trả <c>false</c>.
    /// </param>
    bool Verify(string? passwordHash, string password);
}
