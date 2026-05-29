using FluentValidation;

namespace MFS.Loans.Application.Commands.RejectLoan;

public sealed class RejectLoanValidator : AbstractValidator<RejectLoanCommand>
{
    public RejectLoanValidator()
    {
        RuleFor(x => x.LoanId).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
