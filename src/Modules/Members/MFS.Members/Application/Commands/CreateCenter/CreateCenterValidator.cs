using FluentValidation;

namespace MFS.Members.Application.Commands.CreateCenter;

public sealed class CreateCenterValidator : AbstractValidator<CreateCenterCommand>
{
    public CreateCenterValidator()
    {
        RuleFor(x => x.CenterCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CenterName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BranchCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FieldOfficerId).NotEmpty();
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Union).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Upazila).NotEmpty().MaximumLength(100);
        RuleFor(x => x.District).NotEmpty().MaximumLength(100);
    }
}
