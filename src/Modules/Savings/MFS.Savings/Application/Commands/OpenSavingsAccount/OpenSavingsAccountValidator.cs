using FluentValidation;
using MFS.Savings.Domain;

namespace MFS.Savings.Application.Commands.OpenSavingsAccount;

public sealed class OpenSavingsAccountValidator : AbstractValidator<OpenSavingsAccountCommand>
{
    private static readonly string[] ValidTypes =
        Enum.GetNames<SavingsType>();

    public OpenSavingsAccountValidator()
    {
        RuleFor(x => x.MemberId).GreaterThan(0);
        RuleFor(x => x.Type).NotEmpty()
            .Must(t => ValidTypes.Contains(t, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Type must be one of: {string.Join(", ", ValidTypes)}");
        RuleFor(x => x.InterestRate).InclusiveBetween(0, 25);
    }
}
