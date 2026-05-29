using FluentValidation;

namespace MFS.Collections.Application.Commands.OpenCollectionSheet;

public sealed class OpenCollectionSheetValidator : AbstractValidator<OpenCollectionSheetCommand>
{
    public OpenCollectionSheetValidator()
    {
        RuleFor(x => x.CenterId).GreaterThan(0);
        RuleFor(x => x.FieldOfficerId).NotEmpty().MaximumLength(500);
        RuleFor(x => x.CollectionDate).NotEmpty()
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
            .WithMessage("Collection date cannot be in the future.");
    }
}
