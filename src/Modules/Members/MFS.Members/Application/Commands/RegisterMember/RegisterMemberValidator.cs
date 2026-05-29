using FluentValidation;

namespace MFS.Members.Application.Commands.RegisterMember;

public sealed class RegisterMemberValidator : AbstractValidator<RegisterMemberCommand>
{
    public RegisterMemberValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FatherName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MotherName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NationalId).NotEmpty().Matches(@"^\d{10}$|^\d{17}$")
            .WithMessage("NID must be 10 or 17 digits.");
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^01[3-9]\d{8}$")
            .WithMessage("Phone must be a valid Bangladeshi mobile number.");
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Upazila).NotEmpty().MaximumLength(100);
        RuleFor(x => x.District).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DateOfBirth).NotEmpty().LessThan(DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18)))
            .WithMessage("Member must be at least 18 years old.");
        RuleFor(x => x.Gender).NotEmpty().Must(g => new[] { "Male", "Female", "Other" }.Contains(g, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Gender must be Male, Female, or Other.");
    }
}
