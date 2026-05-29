using FluentValidation;
using MFS.Identity.Application.Models;
using MFS.Identity.Domain;

namespace MFS.Identity.Application.Validators;

public sealed class CreateOfficeUserValidator : AbstractValidator<CreateOfficeUserRequest>
{
    public CreateOfficeUserValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100)
            .Matches(@"^[a-z0-9._-]+$")
            .WithMessage("Username must be lowercase letters, digits, dots, underscores or hyphens.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.InitialPassword).NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.BranchCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Roles).NotEmpty().WithMessage("At least one role must be assigned.");
        RuleForEach(x => x.Roles)
            .Must(r => OfficeUserRoles.All.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", OfficeUserRoles.All)}");
    }
}
