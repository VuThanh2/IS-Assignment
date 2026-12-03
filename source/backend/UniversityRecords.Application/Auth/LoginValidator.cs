using FluentValidation;

namespace UniversityRecords.Application;

/// <summary>
/// Không kiểm tra định dạng username: sai định dạng phải nhận cùng 401 như sai mật khẩu,
/// chỉ chặn input rỗng hoặc quá dài.
/// </summary>
public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public const int UsernameMaxLength = 64;

    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(UsernameMaxLength);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(CreateUserValidator.PasswordMaxLength);
    }
}
