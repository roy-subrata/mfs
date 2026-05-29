using FluentValidation;
using MFS.Identity.Application.Models;
using MFS.Identity.Domain;

namespace MFS.Identity.Application.Validators;

public sealed class AssignRolesValidator : AbstractValidator<AssignRolesRequest>
{
    public AssignRolesValidator()
    {
        RuleFor(x => x.Roles).NotEmpty().WithMessage("At least one role must be specified.");
        RuleForEach(x => x.Roles)
            .Must(r => OfficeUserRoles.All.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", OfficeUserRoles.All)}");
    }
}
