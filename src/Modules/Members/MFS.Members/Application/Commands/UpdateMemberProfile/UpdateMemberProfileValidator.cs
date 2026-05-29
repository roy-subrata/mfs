using FluentValidation;

namespace MFS.Members.Application.Commands.UpdateMemberProfile;

public sealed class UpdateMemberProfileValidator : AbstractValidator<UpdateMemberProfileCommand>
{
    public UpdateMemberProfileValidator()
    {
        RuleFor(x => x.MemberId).GreaterThan(0);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Upazila).NotEmpty().MaximumLength(100);
        RuleFor(x => x.District).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^01[3-9]\d{8}$")
            .WithMessage("Phone must be a valid Bangladeshi mobile number.");
    }
}
