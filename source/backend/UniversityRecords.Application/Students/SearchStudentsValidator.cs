using FluentValidation;

namespace UniversityRecords.Application;

public sealed class SearchStudentsValidator : AbstractValidator<SearchStudentsRequest>
{
    public const int SearchMaxLength = 50;

    public SearchStudentsValidator()
    {
        RuleFor(x => x.Search).MaximumLength(SearchMaxLength);
    }
}
