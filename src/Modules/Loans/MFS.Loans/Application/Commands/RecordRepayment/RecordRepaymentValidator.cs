using FluentValidation;

namespace MFS.Loans.Application.Commands.RecordRepayment;

public sealed class RecordRepaymentValidator : AbstractValidator<RecordRepaymentCommand>
{
    public RecordRepaymentValidator()
    {
        RuleFor(x => x.LoanId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Repayment amount must be positive.");
        RuleFor(x => x.CollectionDate).NotEmpty();
    }
}
