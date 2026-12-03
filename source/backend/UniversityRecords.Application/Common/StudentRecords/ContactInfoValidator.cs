using FluentValidation;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class ContactInfoValidator : AbstractValidator<ContactInfoDto>
{
    public ContactInfoValidator()
    {
        RuleFor(x => x.Email).Must(ContactInfo.IsValidEmail).WithMessage(StudentErrors.InvalidEmail.Message);
        RuleFor(x => x.Phone).Must(ContactInfo.IsValidPhone).WithMessage(StudentErrors.InvalidPhone.Message);
        RuleFor(x => x.Address).Must(ContactInfo.IsValidAddress).WithMessage(StudentErrors.InvalidAddress.Message);
    }
}
