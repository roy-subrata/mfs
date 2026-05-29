using FluentValidation;

namespace MFS.Loans.Application.Commands.ApplyLoan;

public sealed class ApplyLoanValidator : AbstractValidator<ApplyLoanCommand>
{
    public ApplyLoanValidator()
    {
        RuleFor(x => x.MemberId).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.GroupId).GreaterThan(0);
        RuleFor(x => x.CenterId).GreaterThan(0);
        RuleFor(x => x.PrincipalAmount).GreaterThan(0)
            .WithMessage("Principal amount must be greater than zero.");
        RuleFor(x => x.TenureInstallments).InclusiveBetween(4, 104)
            .WithMessage("Tenure must be between 4 and 104 installments.");
    }
}
