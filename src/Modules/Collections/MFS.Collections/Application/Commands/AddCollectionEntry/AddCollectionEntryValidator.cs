using FluentValidation;

namespace MFS.Collections.Application.Commands.AddCollectionEntry;

public sealed class AddCollectionEntryValidator : AbstractValidator<AddCollectionEntryCommand>
{
    public AddCollectionEntryValidator()
    {
        RuleFor(x => x.SheetId).GreaterThan(0);
        RuleFor(x => x.MemberId).GreaterThan(0);
        RuleFor(x => x.LoanAccountId).GreaterThan(0);
        RuleFor(x => x.LoanInstallment).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SavingsDeposit).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => x.LoanInstallment > 0 || x.SavingsDeposit > 0)
            .WithMessage("At least one of LoanInstallment or SavingsDeposit must be greater than zero.");
    }
}
