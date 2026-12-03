using FluentValidation;

namespace UniversityRecords.Application;

public sealed class ListAuditLogsValidator : AbstractValidator<ListAuditLogsRequest>
{
    public ListAuditLogsValidator()
    {
        RuleFor(x => x.EventType).IsInEnum();
        RuleFor(x => x.Page).InclusiveBetween(1, ListAuditLogsRequest.MaxPage);
        RuleFor(x => x.PageSize).InclusiveBetween(1, ListAuditLogsRequest.MaxPageSize);
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("'To' must not be earlier than 'From'.");
    }
}
