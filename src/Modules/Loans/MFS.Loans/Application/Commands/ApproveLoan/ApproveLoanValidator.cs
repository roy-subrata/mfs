using FluentValidation;

namespace MFS.Loans.Application.Commands.ApproveLoan;

public sealed class ApproveLoanValidator : AbstractValidator<ApproveLoanCommand>
{
    public ApproveLoanValidator() => RuleFor(x => x.LoanId).GreaterThan(0);
}
