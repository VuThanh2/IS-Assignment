using FluentValidation;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class UpdateStudentValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentValidator()
    {
        RuleFor(x => x.StudentCode)
            .Must(code => StudentCode.Create(code).IsSuccess)
            .WithMessage(StudentErrors.InvalidStudentCode.Message);
        RuleFor(x => x.FullName)
            .Must(StudentProfile.IsValidFullName)
            .WithMessage(StudentErrors.InvalidFullName.Message);
        RuleFor(x => x.ContactInfo).NotNull().SetValidator(new ContactInfoValidator());
    }
}
