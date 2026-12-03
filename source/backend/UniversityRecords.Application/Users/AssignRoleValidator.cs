using FluentValidation;
using UniversityRecords.Domain;

namespace UniversityRecords.Application;

public sealed class AssignRoleValidator : AbstractValidator<AssignRoleRequest>
{
    public AssignRoleValidator()
    {
        RuleFor(x => x.Role).IsInEnum().WithMessage(UserErrors.InvalidRole.Message);
    }
}
