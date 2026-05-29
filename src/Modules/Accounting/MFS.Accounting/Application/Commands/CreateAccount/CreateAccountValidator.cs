using FluentValidation;
using MFS.Accounting.Domain;

namespace MFS.Accounting.Application.Commands.CreateAccount;

public sealed class CreateAccountValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountValidator()
    {
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Type).NotEmpty()
            .Must(t => Enum.TryParse<AccountType>(t, true, out _))
            .WithMessage($"Type must be one of: {string.Join(", ", Enum.GetNames<AccountType>())}");
        RuleFor(x => x.Nature).NotEmpty()
            .Must(n => Enum.TryParse<AccountNature>(n, true, out _))
            .WithMessage($"Nature must be one of: {string.Join(", ", Enum.GetNames<AccountNature>())}");
    }
}
