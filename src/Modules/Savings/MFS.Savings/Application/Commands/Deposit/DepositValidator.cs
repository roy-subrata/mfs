using FluentValidation;

namespace MFS.Savings.Application.Commands.Deposit;

public sealed class DepositValidator : AbstractValidator<DepositCommand>
{
    public DepositValidator()
    {
        RuleFor(x => x.AccountId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Deposit amount must be greater than zero.");
        RuleFor(x => x.Reference).NotEmpty().MaximumLength(100);
    }
}
