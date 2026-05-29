using FluentValidation;
using MFS.Identity.Application.Models;

namespace MFS.Identity.Application.Validators;

public sealed class UpdateOfficeUserValidator : AbstractValidator<UpdateOfficeUserRequest>
{
    public UpdateOfficeUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.BranchCode).NotEmpty().MaximumLength(20);
    }
}
