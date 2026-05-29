using FluentValidation;

namespace MFS.Savings.Application.Commands.Withdraw;

public sealed class WithdrawValidator : AbstractValidator<WithdrawCommand>
{
    public WithdrawValidator()
    {
        RuleFor(x => x.AccountId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Withdrawal amount must be greater than zero.");
        RuleFor(x => x.Reference).NotEmpty().MaximumLength(100);
    }
}
