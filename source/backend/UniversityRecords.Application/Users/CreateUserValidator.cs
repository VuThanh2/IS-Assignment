using FluentValidation;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public const int PasswordMinLength = 8;

    // Giới hạn trên để chặn DoS bằng mật khẩu cực dài khi hash.
    public const int PasswordMaxLength = 128;

    public CreateUserValidator()
    {
        RuleFor(x => x.Username)
            .Must(username => Username.Create(username).IsSuccess)
            .WithMessage(UserErrors.InvalidUsername.Message);

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(PasswordMinLength, PasswordMaxLength)
            .WithMessage($"Password must be {PasswordMinLength}-{PasswordMaxLength} characters.");
    }
}
